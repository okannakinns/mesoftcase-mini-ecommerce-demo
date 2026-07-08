document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll(".quantity-controls button:not(:disabled)").forEach((button) => {
    button.addEventListener("click", () => {
      button.closest("form")?.classList.add("is-submitting");
    });
  });
});
