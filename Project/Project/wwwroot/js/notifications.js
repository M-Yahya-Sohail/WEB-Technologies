"use strict";

(() => {

    const toastElement =
        document.getElementById("notificationToast");

    // Only authenticated pages have the notification UI.
    if (!toastElement) {
        return;
    }

    if (typeof signalR === "undefined") {
        console.error("SignalR JavaScript client was not loaded.");
        return;
    }

    if (typeof bootstrap === "undefined") {
        console.error("Bootstrap JavaScript was not loaded.");
        return;
    }

    const titleElement =
        document.getElementById("notificationTitle");

    const messageElement =
        document.getElementById("notificationMessage");

    const actionLink =
        document.getElementById("notificationActionLink");

    const toast = new bootstrap.Toast(toastElement, {
        delay: 8000,
        autohide: true
    });

    // Create SignalR connection.
    const connection =
        new signalR.HubConnectionBuilder()
            .withUrl("/hubs/notifications")
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.Warning)
            .build();

    // Receive notification from server.
    connection.on("ReceiveNotification", (notification) => {

        if (!notification) {
            return;
        }

        titleElement.textContent =
            notification.title || "Notification";

        messageElement.textContent =
            notification.message || "";

        if (notification.actionUrl) {

            actionLink.href = notification.actionUrl;

            actionLink.hidden = false;

        } else {

            actionLink.hidden = true;

        }

        toast.show();

        console.log(
            "Notification received:",
            notification.title
        );
    });

    // Initial connection and retry.
    async function startConnection() {

        if (
            connection.state !==
            signalR.HubConnectionState.Disconnected
        ) {
            return;
        }

        try {

            await connection.start();

            console.log("SignalR connected successfully.");

        }
        catch (error) {

            console.error(
                "SignalR connection failed:",
                error
            );

            window.setTimeout(startConnection, 5000);

        }
    }

    // Connection lost.
    connection.onreconnecting(() => {

        console.warn("SignalR reconnecting...");

    });

    // Connection restored.
    connection.onreconnected(() => {

        console.log("SignalR reconnected successfully.");

    });

    // Automatic reconnect attempts exhausted.
    connection.onclose(() => {

        console.warn(
            "SignalR disconnected. Trying again..."
        );

        window.setTimeout(startConnection, 5000);

    });

    // Start connection.
    startConnection();

})();