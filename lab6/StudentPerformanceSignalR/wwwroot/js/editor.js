import { $, el, find, format, nameOf, sections, today, money } from "./records.js";
import { errorMessage } from "./connection.js";

const dialog = $("#editor"), fields = $("#fields"), submit = $("#submit");
const message = $("#formError"), conflict = $("#conflict");
let current, data, online = false, busy = false;

function controls() {
    fields.disabled = busy;
    submit.disabled = busy || !online || !conflict.hidden;
    $("#cancel").disabled = $("#close").disabled = busy;
}

function options(select, key, value) {
    select.replaceChildren(new Option("Виберіть зі списку", ""));
    for (const item of data[key]) select.add(new Option(format(data, key, item.id), item.id));
    select.value = String(value ?? "");
    const hint = select.nextElementSibling;
    hint.textContent = "";
    if (!data[key].length) hint.textContent = "Спочатку додайте запис у розділі «" + sections[key].title + "».";
    else if (key === "subjects" && select.value) {
        const subject = find(data, "subjects", select.value);
        hint.textContent = "Викладач: " + nameOf(find(data, "teachers", subject.teacherID));
    }
}

// Свіжі дані не повинні стирати введений у формі текст.
export function syncEditor(snapshot, connected) {
    data = snapshot;
    online = connected;
    if (!dialog.open) return;
    const {key, row, mode} = current;
    const latest = row.id ? find(data, key, row.id) : null;
    let issue = "";
    if (!online) issue = "З’єднання перервано. Зачекайте на відновлення зв’язку.";
    else if (row.id && !latest) issue = "Цей запис уже видалено. Закрийте форму.";
    else if (row.id && row.version !== latest.version)
        issue = "Запис змінився в іншій вкладці. Закрийте форму й відкрийте його повторно.";
    conflict.hidden = !issue;
    conflict.textContent = issue;
    if (mode === "edit") {
        for (const select of fields.querySelectorAll("select")) options(select, select.dataset.source, select.value);
    } else details();
    controls();
}

function details() {
    const {key, row, mode} = current;
    const dl = el("dl");
    for (const [field, label, type] of sections[key].fields) {
        const value = field === "scholarshipAmount" ? money(row[field]) : format(data, type, row[field]);
        dl.append(el("dt", label), el("dd", value));
        if (field === "subjectID") {
            const subject = find(data, "subjects", row.subjectID);
            dl.append(el("dt", "Викладач"), el("dd", nameOf(find(data, "teachers", subject?.teacherID))));
        }
    }
    fields.replaceChildren(dl);
    if (mode === "delete") fields.append(el("p", "Після підтвердження відновити запис через журнал буде неможливо.", "confirm"));
}

function editFields() {
    const {key, row} = current;
    fields.replaceChildren();
    for (const [field, text, type, max] of sections[key].fields) {
        const group = el("div");
        const label = el("label", text);
        if (field === "middleName") label.append(el("span", " (необов’язково)", "muted"));
        label.htmlFor = field;
        const list = Object.hasOwn(sections, type);
        const input = el(list ? "select" : "input");
        input.id = input.name = field;
        input.required = field !== "middleName";
        const error = el("span", "", "validation-message");
        error.id = field + "-error";
        input.setAttribute("aria-describedby", error.id);
        group.append(label, input);
        if (list) {
            input.dataset.source = type;
            group.append(el("small", "", "teacher"));
            options(input, type, row[field]);
            input.onchange = () => options(input, type, input.value);
        } else {
            input.type = type;
            if (max) input.maxLength = max;
            if (field === "birthDate") input.max = today();
            if (type === "number") {
                input.min = "0";
                input.max = field === "grade" ? "100" : "99999999.99";
                input.step = field === "grade" ? "1" : "0.01";
            }
            input.value = row[field] ?? "";
        }
        input.oninput = () => {
            input.removeAttribute("aria-invalid");
            error.textContent = "";
            message.hidden = true;
        };
        group.append(error);
        fields.append(group);
    }
}

function readFields() {
    const {key, row} = current;
    const values = {id: row.id || 0, version: row.version || null};
    let invalid;
    for (const [field, , type] of sections[key].fields) {
        const input = fields.querySelector("#" + field);
        const raw = input.value.trim();
        let warning = "";
        if (!raw && input.required) warning = "Заповніть це поле.";
        else if (field === "grade" && !input.validity.valid) warning = "Оцінка має бути цілим числом від 0 до 100.";
        else if (field === "scholarshipAmount" && !input.validity.valid)
            warning = "Вкажіть суму від 0 до 99 999 999,99 грн з точністю до копійок.";
        else if (field === "birthDate" && raw > today()) warning = "Дата народження не може бути в майбутньому.";
        else if (!input.validity.valid || (type === "date" && raw.length !== 10)) warning = "Перевірте значення поля.";
        input.setAttribute("aria-invalid", String(!!warning));
        $("#" + field + "-error").textContent = warning;
        if (warning) invalid ??= input;
        values[field] = type === "number" || input.tagName === "SELECT" ? Number(raw) : raw || null;
    }
    if (invalid) { invalid.focus(); return null; }
    return values;
}

export function openEditor(key, mode, row = {}) {
    const section = sections[key];
    if (!row.id) row = {id: 0, examDate: today(), scholarshipAmount: 0};
    current = {key, mode, row};
    $("#formTitle").textContent = mode === "delete" ? "Видалити " + section.object + "?"
        : mode === "details" ? section.title + " · Деталі"
        : (row.id ? "Редагувати " : "Додати ") + section.object;
    message.hidden = conflict.hidden = true;
    submit.textContent = mode === "delete" ? "Видалити" : mode === "details" ? "Редагувати" : "Зберегти";
    submit.classList.toggle("danger", mode === "delete");
    $("#cancel").textContent = mode === "details" ? "Закрити" : "Скасувати";
    if (mode === "edit") editFields(); else details();
    controls();
    if (!dialog.open) dialog.showModal();
    if (mode === "delete") $("#cancel").focus();
    else (fields.querySelector("input,select") ?? submit).focus();
}

export function initEditor(api, saved) {
    $("#cancel").onclick = $("#close").onclick = () => dialog.close();
    dialog.oncancel = e => { if (busy) e.preventDefault(); };
    $("#record").onsubmit = async e => {
        e.preventDefault();
        if (!current || submit.disabled) return;
        const {key, row, mode} = current;
        if (mode === "details") { openEditor(key, "edit", row); return; }
        const form = mode === "edit" ? readFields() : null;
        if (mode === "edit" && !form) return;
        message.hidden = true;
        busy = true;
        controls();
        try {
            const type = sections[key].type;
            const change = mode === "delete" ? await api.remove(type, row) : await api.save(type, form);
            dialog.close();
            saved(change);
        } catch (e) {
            message.textContent = errorMessage(e);
            message.hidden = false;
        } finally { busy = false; controls(); }
    };
}
