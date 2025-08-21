importScripts('https://www.gstatic.com/firebasejs/10.4.0/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/10.4.0/firebase-messaging-compat.js');


firebase.initializeApp({
    apiKey: "AIzaSyBVSSYHOMwkNMM5N7UCyMF3m9JjXnVedp4",
    projectId: "calendriersagents.firebaseapp.com",
    messagingSenderId: "200699747791",
    appId: "1:200699747791:web:e9da403fc6712cf32d86ba"
});

const messaging = firebase.messaging();

// ✅ Afficher la notification même si la page est fermée
messaging.onBackgroundMessage(function (payload) {
    console.log('[firebase-messaging-sw.js] 📩 Message reçu en arrière-plan:', payload);

    const notificationTitle = payload.notification?.title || "Notification";
    const notificationOptions = {
        body: payload.notification?.body,
        icon: '/icon-192.png'
    };

    self.registration.showNotification(notificationTitle, notificationOptions);
});
