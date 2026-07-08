document.addEventListener("DOMContentLoaded", () => {
  const grid = document.querySelector("[data-product-grid]");
  const loader = document.querySelector("[data-catalog-loader]");

  if (!grid || !loader || !window.IntersectionObserver) {
    return;
  }

  const loaderText = loader.querySelector("[data-loader-text]");
  let isLoading = false;
  let isLoaderNearViewport = false;
  let nextUrl = readNextUrl();
  let lastLoadScrollY = window.scrollY;

  const minimumScrollDelta = 80;
  const minimumLoadingDuration = 350;

  const observer = new IntersectionObserver(
    (entries) => {
      isLoaderNearViewport = entries.some((entry) => entry.isIntersecting);
      tryLoadNextPage();
    },
    { rootMargin: "0px 0px 180px 0px" });

  if (!nextUrl) {
    setComplete();
    return;
  }

  setIdle();
  observer.observe(loader);
  window.addEventListener("scroll", handleScroll, { passive: true });

  function handleScroll() {
    tryLoadNextPage();
  }

  function tryLoadNextPage() {
    if (isLoaderNearViewport && hasScrolledSinceLastLoad()) {
      loadNextPage();
    }
  }

  function hasScrolledSinceLastLoad() {
    return window.scrollY > lastLoadScrollY + minimumScrollDelta;
  }

  async function loadNextPage() {
    if (isLoading || !nextUrl || !hasScrolledSinceLastLoad()) {
      return;
    }

    setLoading();
    const loadingStartedAt = Date.now();

    try {
      const response = await fetch(nextUrl, {
        headers: { "X-Requested-With": "XMLHttpRequest" }
      });

      if (!response.ok) {
        throw new Error(`Catalog request failed with status ${response.status}`);
      }

      const html = await response.text();
      const fragment = document.createElement("template");
      fragment.innerHTML = html.trim();

      const cards = Array.from(fragment.content.querySelectorAll(".product-card"));
      const meta = fragment.content.querySelector("[data-catalog-page-meta]");

      await waitForMinimumLoadingTime(loadingStartedAt);

      cards.forEach((card) => grid.appendChild(card));
      nextUrl = meta?.dataset.nextUrl || "";
      lastLoadScrollY = window.scrollY;

      if (!nextUrl) {
        setComplete();
        stopListening();
      } else {
        setIdle();
      }
    } catch {
      setError();
      stopListening();
    } finally {
      isLoading = false;
    }
  }

  function setIdle() {
    loader.classList.add("is-idle");
    loader.classList.remove("is-complete", "is-error", "is-loading");
    if (loaderText) {
      loaderText.textContent = loader.dataset.idleText || "";
    }
  }

  function setLoading() {
    isLoading = true;
    loader.classList.add("is-loading");
    loader.classList.remove("is-idle", "is-complete", "is-error");
    if (loaderText) {
      loaderText.textContent = loader.dataset.loadingText || "";
    }
  }

  function setComplete() {
    loader.classList.add("is-complete");
    loader.classList.remove("is-idle", "is-error", "is-loading");
    if (loaderText) {
      loaderText.textContent = loader.dataset.completeText || "";
    }
  }

  function setError() {
    loader.classList.add("is-error");
    loader.classList.remove("is-idle", "is-complete", "is-loading");
    if (loaderText) {
      loaderText.textContent = loader.dataset.errorText || "";
    }
  }

  function stopListening() {
    observer.disconnect();
    window.removeEventListener("scroll", handleScroll);
  }

  function readNextUrl() {
    const meta = grid.querySelector("[data-catalog-page-meta]");
    const url = meta?.dataset.nextUrl || "";
    meta?.remove();
    return url;
  }

  async function waitForMinimumLoadingTime(startedAt) {
    const elapsed = Date.now() - startedAt;
    const remaining = minimumLoadingDuration - elapsed;

    if (remaining > 0) {
      await new Promise((resolve) => setTimeout(resolve, remaining));
    }
  }
});
