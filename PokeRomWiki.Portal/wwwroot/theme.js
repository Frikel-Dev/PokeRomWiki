const themeStorageKey = "pokeromwiki-theme";

export function initializeTheme() {
    const storedTheme = localStorage.getItem(themeStorageKey);
    const theme = storedTheme === "light" || storedTheme === "dark"
        ? storedTheme
        : window.matchMedia("(prefers-color-scheme: dark)").matches
            ? "dark"
            : "light";

    document.documentElement.dataset.theme = theme;
    return theme;
}

export function setTheme(theme) {
    if (theme !== "light" && theme !== "dark") {
        throw new Error(`Unsupported theme: ${theme}`);
    }

    localStorage.setItem(themeStorageKey, theme);
    document.documentElement.dataset.theme = theme;
}
