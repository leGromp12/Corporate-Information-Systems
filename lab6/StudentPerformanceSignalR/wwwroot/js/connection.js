// Усі дані проходять через хаб. Після відновлення зв’язку запитуємо
// актуальний журнал, щоб бачити зміни, пропущені під час розриву.
export function createConnection(onState, onChange) {
    const hub = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/journal")
        .withAutomaticReconnect([0, 1500, 4000, 8000])
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    hub.on("JournalChanged", onChange);
    hub.onreconnecting(() => onState(false, "Відновлення…"));
    hub.onreconnected(() => onState(true, "Підключено"));
    hub.onclose(() => {
        onState(false, "Немає зв’язку");
        setTimeout(start, 4000);
    });

    async function start() {
        if (hub.state !== signalR.HubConnectionState.Disconnected) return;
        try {
            await hub.start();
            onState(true, "Підключено");
        } catch {
            onState(false, "Повторна спроба…");
            setTimeout(start, 4000);
        }
    }

    return {
        start,
        read: () => hub.invoke("GetJournal"),
        save: (type, form) => hub.invoke("Save" + type, form),
        remove: (type, row) => hub.invoke("Delete" + type, row.id, row.version)
    };
}

export function errorMessage(e) {
    const msg = String(e?.message || "");
    const at = msg.indexOf("HubException: ");
    return at < 0 ? "Не вдалося виконати запит. Перевірте зв’язок та оновіть журнал перед повторною спробою."
        : msg.slice(at + "HubException: ".length);
}
