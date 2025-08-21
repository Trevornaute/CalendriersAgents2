window.playNotificationSound = () => {
    const audio = document.getElementById('notificationSound');
    if (audio) {
        audio.play();
    }
};
