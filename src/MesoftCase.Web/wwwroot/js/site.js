document.addEventListener("DOMContentLoaded", () => {
  const alerts = document.querySelectorAll(".app-alert");

  alerts.forEach((alert) => {
    window.setTimeout(() => {
      if (window.bootstrap) {
        const instance = window.bootstrap.Alert.getOrCreateInstance(alert);
        instance.close();
      }
    }, 6000);
  });
});
