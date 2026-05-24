(() => {
  const control = document.querySelector("[data-parts-control]");
  if (!control) {
    return;
  }

  const input = control.querySelector("[data-parts-input]");
  const addButton = control.querySelector("[data-parts-add]");
  const hiddenInput = control.querySelector("[data-parts-hidden]");
  const chipsContainer = control.querySelector("[data-parts-chips]");
  const suggestions = control.querySelector("[data-parts-suggestions]");
  const searchUrl = control.dataset.searchUrl;
  let parts = hiddenInput.value
    .split(",")
    .map(value => value.trim())
    .filter(Boolean);
  let timeoutId;

  const sync = () => {
    hiddenInput.value = parts.join(", ");
    chipsContainer.replaceChildren();
    parts.forEach(part => {
      const chip = document.createElement("span");
      chip.className = "part-chip";
      chip.append(document.createTextNode(part));

      const remove = document.createElement("button");
      remove.type = "button";
      remove.setAttribute("aria-label", `${part} parçasını kaldır`);
      remove.textContent = "\u00d7";
      remove.addEventListener("click", () => {
        parts = parts.filter(value => value.toLocaleLowerCase() !== part.toLocaleLowerCase());
        sync();
      });
      chip.append(remove);
      chipsContainer.append(chip);
    });
  };

  const closeSuggestions = () => {
    suggestions.replaceChildren();
    suggestions.classList.add("d-none");
  };

  const addPart = value => {
    const part = value.trim();
    if (!part) {
      return;
    }
    if (!parts.some(current => current.toLocaleLowerCase() === part.toLocaleLowerCase())) {
      parts.push(part);
      sync();
    }
    input.value = "";
    closeSuggestions();
  };

  const displaySuggestions = results => {
    suggestions.replaceChildren();
    if (!results.length) {
      closeSuggestions();
      return;
    }
    results.forEach(result => {
      const button = document.createElement("button");
      button.type = "button";
      button.className = "suggestion-button";
      button.textContent = result;
      button.addEventListener("click", () => addPart(result));
      suggestions.append(button);
    });
    suggestions.classList.remove("d-none");
  };

  input.addEventListener("input", () => {
    window.clearTimeout(timeoutId);
    const term = input.value.trim();
    if (!term) {
      closeSuggestions();
      return;
    }
    timeoutId = window.setTimeout(async () => {
      try {
        const response = await fetch(`${searchUrl}?term=${encodeURIComponent(term)}`);
        if (response.ok) {
          displaySuggestions(await response.json());
        }
      } catch {
        closeSuggestions();
      }
    }, 180);
  });

  input.addEventListener("keydown", event => {
    if (event.key === "Enter") {
      event.preventDefault();
      addPart(input.value);
    }
  });
  addButton.addEventListener("click", () => addPart(input.value));
  document.addEventListener("click", event => {
    if (!control.contains(event.target)) {
      closeSuggestions();
    }
  });

  sync();
})();

const initializeMarkdownEditors = () => {
  document.querySelectorAll(".markdown-editor").forEach(textarea => {
    if (textarea.dataset.markdownReady === "true" || typeof EasyMDE === "undefined") {
      return;
    }

    textarea.dataset.markdownReady = "true";
    const isSmall = textarea.classList.contains("markdown-editor-small");
    new EasyMDE({
      element: textarea,
      autofocus: false,
      forceSync: true,
      minHeight: isSmall ? "120px" : "260px",
      spellChecker: false,
      status: false,
      toolbar: [
        "bold",
        "italic",
        "heading",
        "|",
        "quote",
        "unordered-list",
        "ordered-list",
        "|",
        "link",
        "preview",
        "side-by-side",
        "fullscreen",
        "|",
        "guide"
      ]
    });
  });
};

if (document.readyState === "loading") {
  document.addEventListener("DOMContentLoaded", initializeMarkdownEditors);
} else {
  initializeMarkdownEditors();
}
