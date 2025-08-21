import { initializeApp } from 'https://www.gstatic.com/firebasejs/10.4.0/firebase-app.js';
import { getMessaging, getToken, onMessage } from 'https://www.gstatic.com/firebasejs/10.4.0/firebase-messaging.js';


const firebaseConfig = {
    apiKey: "AIzaSyBVSSYHOMwkNMM5N7UCyMF3m9JjXnVedp4",
    authDomain: "calendriersagents.firebaseapp.com",
    projectId: "calendriersagents",
    storageBucket: "calendriersagents.appspot.com",
    messagingSenderId: "200699747791",
    appId: "1:200699747791:web:e9da403fc6712cf32d86ba"
};

const app = initializeApp(firebaseConfig);
const messaging = getMessaging(app);

window.getFcmToken = async function (vapidKey) {
    try {
        const permission = await Notification.requestPermission();
        if (permission !== 'granted') {
            throw new Error("Notification permission not granted");
        }
        const registration = await navigator.serviceWorker.register("/firebase-messaging-sw.js");

        const token = await getToken(messaging, {
            vapidKey: 'BI_-UPDLPj0RLybouyoj8fkJg7-DsZLbP4Rby2vKS_jK2sYn3fmK-yk5ufwhb-YrGObwr9Gj_zi0sxquZMK9AmM',
            serviceWorkerRegistration: registration
        });

        console.log("✅ Token FCM :", token);
        return token;
    } catch (error) {
        console.error("❌ Erreur FCM :", error);
        return null;
    }
};

// 📩 Écoute des messages en premier plan
/*onMessage(messaging, (payload) => {
    // Optionnel : afficher une alerte ou une notification custom ici
    alert(`🔔 ${payload.notification.title}\n${payload.notification.body}`);
});*/


// 📩 Écoute des messages en premier plan
onMessage(messaging, (payload) => {
    console.log("📨 Message reçu en foreground :", payload);

    if (Notification.permission === "granted") {
        new Notification(payload.notification.title, {
            body: payload.notification.body,
            icon: "/icon-192.png" // facultatif : une icône de notification
        });
    }
});

