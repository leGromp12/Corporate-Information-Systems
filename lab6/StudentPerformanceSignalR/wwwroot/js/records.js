// Спільні описи полів для трьох дій: додавання, редагування та перегляду.
const person = [
    ["lastName", "Прізвище", "text", 50],
    ["firstName", "Ім’я", "text", 50],
    ["middleName", "По батькові", "text", 50]
];
export const sections = {
    overview: {
        title: "Успішність студентів",
        headers: ["Студент / дата народження", "Телефон / адреса", "Стипендія",
            "Предмет / викладач", "Дата іспиту", "Оцінка"]
    },
    students: {
        title: "Студенти", type: "Student", object: "студента",
        headers: ["ПІБ", "Домашня адреса", "Телефон", "Дата народження", "Стипендія", "Дії"],
        fields: [...person, ["address", "Домашня адреса", "text", 200], ["phone", "Телефон", "tel", 20],
            ["birthDate", "Дата народження", "date"], ["scholarshipAmount", "Стипендія, грн", "number"]]
    },
    teachers: {
        title: "Викладачі", type: "Teacher", object: "викладача",
        headers: ["ПІБ", "Дії"], fields: person
    },
    subjects: {
        title: "Предмети", type: "Subject", object: "предмет",
        headers: ["Назва предмета", "Викладач", "Дії"],
        fields: [["subjectName", "Назва предмета", "text", 100], ["teacherID", "Викладач", "teachers"]]
    },
    examResults: {
        title: "Іспити", type: "ExamResult", object: "результат іспиту",
        headers: ["Студент", "Предмет", "Дата іспиту", "Оцінка", "Дії"],
        fields: [["studentID", "Студент", "students"], ["subjectID", "Предмет", "subjects"],
            ["examDate", "Дата іспиту", "date"], ["grade", "Оцінка", "number"]]
    }
};

export const $ = selector => document.querySelector(selector);
export const nameOf = x => x ? [x.lastName, x.firstName, x.middleName].filter(Boolean).join(" ") : "—";
export const day = iso => iso ? iso.split("-").reverse().join(".") : "—";
export const money = amount => Number(amount).toLocaleString("uk-UA", {
    minimumFractionDigits: 2, maximumFractionDigits: 2
}) + " грн";
export const today = () => {
    const d = new Date();
    return new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().slice(0, 10);
};
export const find = (data, key, id) => data[key].find(x => x.id === Number(id));

// Текст з БД та з форми завжди вставляємо через textContent / value.
export function el(tag, text, css) {
    const node = document.createElement(tag);
    if (text != null) node.textContent = text;
    if (css) node.className = css;
    return node;
}
export function format(data, kind, value) {
    if (kind === "subjects") return find(data, kind, value)?.subjectName || "—";
    if (kind === "teachers" || kind === "students") return nameOf(find(data, kind, value));
    if (kind === "date") return day(value);
    return value ?? "—";
}
export function button(label, handler, css = "link") {
    const b = el("button", label, css);
    b.type = "button";
    b.onclick = handler;
    return b;
}
