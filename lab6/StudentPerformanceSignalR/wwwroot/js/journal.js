import { createConnection, errorMessage } from "./connection.js";
import { $, sections, el, button, find, day, money, nameOf } from "./records.js";
import { initEditor, openEditor, syncEditor } from "./editor.js";

const table = $("#table");
const search = $("#search");
const notice = $("#notice");
const verbs = {created: "Запис додано", updated: "Зміни збережено", deleted: "Запис видалено"};
const remote = {created: "Додано запис", updated: "Змінено запис", deleted: "Видалено запис"};
let key, entity, snapshot, connected = false, latestChange, request = 0;
const api = createConnection(setState, change => changed(change, true));

function setState(online, label) {
    connected = online;
    $("#connection").classList.toggle("online", online);
    $("#connection span").textContent = "SignalR · " + label;
    $("#refresh").disabled = !online;
    $("#add").disabled = true;
    if (online) {
        load();
    } else {
        request++;
        $("#problem").textContent = "Зв’язок із сервером перервано. Журнал підключиться повторно автоматично.";
        $("#problem").hidden = false;
        syncEditor(snapshot, false);
    }
}

function changed(change, fromAnotherTab = false) {
    latestChange = change;
    $("#notice span").textContent = fromAnotherTab
        ? "Оновлено через SignalR. " + remote[change.action] + " у розділі «" + sections[change.entity].title + "»."
        : verbs[change.action] + ".";
    notice.hidden = false;
    load();
}

async function load() {
    if (!connected) return;
    const ticket = ++request;
    $("#refresh").disabled = true;
    try {
        const result = await api.read();
        // Прострочена відповідь не повинна замінити новіший список.
        if (ticket !== request) return;
        snapshot = result;
        $("#demo").hidden = !snapshot.demo;
        $("#problem").hidden = true;
        $("#add").disabled = search.disabled = false;
        $("#updated").textContent = "Останнє оновлення " + new Date().toLocaleTimeString("uk-UA");
        syncEditor(snapshot, true);
        render();
    } catch (e) {
        if (ticket !== request) return;
        $("#problem").textContent = errorMessage(e);
        $("#problem").hidden = false;
        $("#add").disabled = true;
        syncEditor(snapshot, false);
        if (!snapshot) table.tBodies[0].rows[0].cells[0].textContent = "Не вдалося завантажити журнал.";
    } finally {
        if (ticket === request) $("#refresh").disabled = !connected;
    }
}

function actionCell(row) {
    const actions = el("div", null, "row-actions");
    actions.append(button("Деталі", () => openEditor(entity, "details", row)),
        button("Редагувати", () => openEditor(entity, "edit", row)),
        button("Видалити", () => openEditor(entity, "delete", row), "link red"));
    const td = el("td", null, "links");
    td.append(actions);
    return td;
}

function cell(value, extra, style) {
    const td = el("td", null, style);
    td.append(value instanceof Node ? value : String(value ?? "—"));
    if (extra != null) td.append(el("small", extra));
    return td;
}

function rowFor(row) {
    const tr = el("tr");
    tr.dataset.id = row.id;
    const edit = () => openEditor(entity, "edit", row);
    const details = () => openEditor(entity, "details", row);
    const teacher = id => nameOf(find(snapshot, "teachers", id));
    if (key === "students") {
        tr.append(cell(el("strong", nameOf(row))), cell(row.address), cell(row.phone),
            cell(day(row.birthDate)), cell(money(row.scholarshipAmount), null, "num"));
    } else if (key === "teachers") {
        tr.append(cell(el("strong", nameOf(row))));
    } else if (key === "subjects") {
        tr.append(cell(el("strong", row.subjectName)), cell(teacher(row.teacherID)));
    } else {
        const student = find(snapshot, "students", row.studentID);
        const subject = find(snapshot, "subjects", row.subjectID);
        if (key === "overview") {
            const grade = button(String(row.grade), edit, "grade");
            grade.title = "Редагувати результат іспиту";
            tr.append(cell(button(nameOf(student), details, "link name"), day(student?.birthDate)),
                cell(student?.phone, student?.address), cell(student ? money(student.scholarshipAmount) : "—", null, "num"),
                cell(el("strong", subject?.subjectName || "—"), teacher(subject?.teacherID)),
                cell(day(row.examDate)), cell(grade));
        } else {
            tr.append(cell(el("strong", nameOf(student))), cell(subject?.subjectName),
                cell(day(row.examDate)), cell(el("span", row.grade, "grade")));
        }
    }
    if (key !== "overview") tr.append(actionCell(row));
    [...tr.cells].forEach((td, i) => { td.dataset.label = sections[key].headers[i]; });
    if (latestChange?.entity === entity && latestChange.id === row.id) tr.className = "changed";
    return tr;
}

function render() {
    if (!snapshot) return;
    const query = search.value.trim().toLocaleLowerCase("uk");
    const rows = snapshot[entity];
    const body = table.tBodies[0];
    const fragment = document.createDocumentFragment();
    let visible = 0;
    for (const row of rows) {
        const tr = rowFor(row);
        const text = [...tr.querySelectorAll("td:not(.links)")].map(td => td.textContent).join(" ");
        if (query && !text.toLocaleLowerCase("uk").includes(query)) continue;
        fragment.append(tr);
        visible++;
    }
    $("#count").textContent = query ? visible + " з " + rows.length : rows.length;
    if (!visible) {
        const tr = el("tr");
        const td = el("td", query ? "За цим запитом нічого не знайдено." : "У цьому розділі ще немає записів.", "empty");
        td.colSpan = sections[key].headers.length;
        tr.append(td);
        fragment.append(tr);
    }
    body.replaceChildren(fragment);
}

function navigate() {
    const route = location.hash.slice(1);
    key = Object.hasOwn(sections, route) ? route : "overview";
    entity = key === "overview" ? "examResults" : key;
    if ($("#editor").open) $("#editor").close();
    for (const a of document.querySelectorAll(".menu a")) {
        const active = a.hash === "#" + key;
        a.classList.toggle("active", active);
        if (active) a.setAttribute("aria-current","page"); else a.removeAttribute("aria-current");
    }
    search.value = "";
    notice.hidden = true;
    latestChange = null;
    $("#title").textContent = sections[key].title;
    document.title = sections[key].title + " · Журнал";
    $("#add b").textContent = "Додати " + sections[entity].object;
    table.className = key;
    const header = el("tr");
    for (const title of sections[key].headers) header.append(el("th", title));
    table.tHead.replaceChildren(header);
    render();
}

initEditor(api, changed);
$("#add").onclick = () => openEditor(entity, "edit");
$("#refresh").onclick = () => { latestChange = null; notice.hidden = true; load(); };
$("#notice button").onclick = () => { latestChange = null; notice.hidden = true; render(); };
search.oninput = render;
window.addEventListener("hashchange", navigate);
navigate();
api.start();
