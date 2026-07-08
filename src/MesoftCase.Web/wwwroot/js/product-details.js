document.addEventListener("DOMContentLoaded", () => {
  const root = document.querySelector("[data-product-detail]");
  if (!root) {
    return;
  }

  const variants = JSON.parse(root.dataset.variants || "[]");
  const colorButtons = Array.from(root.querySelectorAll("[data-color-name]"));
  const configButtons = Array.from(root.querySelectorAll("[data-config-key]"));
  const variantInput = root.querySelector("#VariantId");
  const priceTarget = root.querySelector("#variant-price");
  const skuTarget = root.querySelector("#variant-sku");
  const stockTarget = root.querySelector("#variant-stock");
  const imageTarget = root.querySelector("#product-image");
  const quantityInput = root.querySelector("#Quantity");
  const addButton = root.querySelector("#add-to-cart-button");
  const addForm = root.querySelector(".add-cart-form");
  const culture = root.dataset.culture || document.documentElement.lang || "tr-TR";
  const messages = {
    quantityInvalidTemplate: root.dataset.quantityInvalidTemplate || "Quantity must be at least 1 and at most {0}.",
    stockUnavailable: root.dataset.stockUnavailable || "Stock information could not be loaded.",
    stockWithCartTemplate: root.dataset.stockWithCartTemplate || "Stock: {0} · In cart: {1} · Available to add: {2}",
    stockSimpleTemplate: root.dataset.stockSimpleTemplate || "Stock: {0}"
  };
  const currency = new Intl.NumberFormat(culture, {
    style: "currency",
    currency: "TRY",
    maximumFractionDigits: 0
  });

  let selectedColor = colorButtons.find((button) => button.classList.contains("is-selected"))?.dataset.colorName;
  let selectedConfig = configButtons.find((button) => button.classList.contains("is-selected"))?.dataset.configKey;

  const findVariant = (colorName, configKey) =>
    variants.find((variant) => variant.colorName === colorName && variant.configurationKey === configKey);

  const availableToAdd = (variant) => Math.max(0, Number(variant?.availableToAdd || 0));

  const formatMessage = (template, ...values) =>
    values.reduce((message, value, index) => message.replaceAll(`{${index}}`, value), template);

  const firstAvailableForColor = (colorName) =>
    variants.find((variant) => variant.colorName === colorName && availableToAdd(variant) > 0);

  const firstAvailableVariant = () =>
    variants.find((variant) => availableToAdd(variant) > 0) || variants[0];

  const formatStockText = (variant) => {
    if (!variant) {
      return messages.stockUnavailable;
    }

    if (Number(variant.quantityInCart || 0) > 0) {
      return formatMessage(
        messages.stockWithCartTemplate,
        variant.stock,
        variant.quantityInCart,
        availableToAdd(variant));
    }

    return formatMessage(messages.stockSimpleTemplate, variant.stock);
  };

  const setPressed = (button, active) => {
    button.classList.toggle("is-selected", active);
    button.setAttribute("aria-pressed", active ? "true" : "false");
  };

  const normalizeSelection = () => {
    let variant = findVariant(selectedColor, selectedConfig);
    if (variant) {
      return variant;
    }

    variant = firstAvailableForColor(selectedColor) || firstAvailableVariant();
    if (!variant) {
      return null;
    }

    selectedColor = variant.colorName;
    selectedConfig = variant.configurationKey;
    return variant;
  };

  const render = () => {
    const selectedVariant = normalizeSelection();

    colorButtons.forEach((button) => {
      const hasStock = variants.some((variant) => variant.colorName === button.dataset.colorName && variant.stock > 0);
      button.disabled = !hasStock;
      setPressed(button, selectedVariant?.colorName === button.dataset.colorName);
    });

    configButtons.forEach((button) => {
      const variant = findVariant(selectedColor, button.dataset.configKey);
      const enabled = Boolean(variant && variant.stock > 0);
      button.disabled = !enabled;
      button.classList.toggle("is-unavailable", !enabled || availableToAdd(variant) <= 0);
      setPressed(button, selectedVariant?.configurationKey === button.dataset.configKey);
    });

    if (!selectedVariant) {
      if (addButton) {
        addButton.disabled = true;
      }
      return;
    }

    variantInput.value = selectedVariant.id;
    priceTarget.textContent = currency.format(selectedVariant.price);
    skuTarget.textContent = selectedVariant.sku;
    stockTarget.textContent = formatStockText(selectedVariant);
    imageTarget.src = selectedVariant.imagePath || "/images/products/fallback.svg";

    const maxQuantity = availableToAdd(selectedVariant);
    quantityInput.max = Math.max(1, maxQuantity).toString();
    quantityInput.disabled = maxQuantity <= 0;

    if (maxQuantity <= 0) {
      quantityInput.value = "0";
    } else if (quantityInput.value === "0") {
      quantityInput.value = "1";
    } else if (quantityInput.value !== "" && Number(quantityInput.value) > maxQuantity) {
      quantityInput.value = maxQuantity.toString();
    }

    addButton.disabled = maxQuantity <= 0;
  };

  colorButtons.forEach((button) => {
    button.addEventListener("click", () => {
      if (button.disabled) {
        return;
      }

      selectedColor = button.dataset.colorName;
      render();
    });
  });

  configButtons.forEach((button) => {
    button.addEventListener("click", () => {
      if (button.disabled) {
        return;
      }

      selectedConfig = button.dataset.configKey;
      render();
    });
  });

  if (quantityInput && addForm) {
    quantityInput.addEventListener("input", () => {
      quantityInput.setCustomValidity("");
    });

    addForm.addEventListener("submit", (event) => {
      const rawValue = quantityInput.value.trim();
      const quantity = Number(rawValue);
      const maxQuantity = Number(quantityInput.max || "10");
      const isValid = rawValue !== "" &&
        Number.isInteger(quantity) &&
        quantity >= 1 &&
        quantity <= maxQuantity;

      if (!isValid) {
        event.preventDefault();
        quantityInput.setCustomValidity(formatMessage(messages.quantityInvalidTemplate, maxQuantity));
        quantityInput.reportValidity();
      }
    });
  }

  render();
});
