window.activityReminder = {
    requestPermission: async () => {
        if (!('Notification' in window)) return 'unsupported';
        if (Notification.permission === 'default') return await Notification.requestPermission();
        return Notification.permission;
    },
    notify: (title, body) => {
        if (!('Notification' in window) || Notification.permission !== 'granted') return;
        try {
            new Notification(title, { body, icon: 'icon-192.png' });
        } catch {
            // Some browsers only allow notifications through an installed service worker.
        }
    }
};
