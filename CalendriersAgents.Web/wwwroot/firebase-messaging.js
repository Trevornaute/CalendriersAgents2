// firebase-messaging.js
// 👉 Déclare ce fichier comme module
export async function getFcmToken() {
    import { initializeApp } from "https://www.gstatic.com/firebasejs/9.6.1/firebase-app.js";
    import { getMessaging, getToken } from "https://www.gstatic.com/firebasejs/9.6.1/firebase-messaging.js";

    const firebaseConfig = {
        apiKey: "AIzaSyBVSSYHOMwkNMM5N7UCyMF3m9JjXnVedp4",
        projectId: "calendriersagents",
        messagingSenderId: "200699747791",
        appId: "1:200699747791:web:e9da403fc6712cf32d86ba"
    };

    const app = initializeApp(firebaseConfig);
    const messaging = getMessaging(app);

    try {
        const currentToken = await getToken(messaging, {
            vapidKey: "BI_-UPDLPj0RLybouyoj8fkJg7-DsZLbP4Rby2vKS_jK2sYn3fmK-yk5ufwhb-YrGObwr9Gj_zi0sxquZMK9AmM"
        });
        return currentToken;
    } catch (error) {
        console.error("Erreur de récupération du token FCM", error);
        return null;
    }
}
