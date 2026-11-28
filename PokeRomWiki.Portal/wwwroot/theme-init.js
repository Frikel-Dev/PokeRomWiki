const storageKey = "pokeromwiki-theme";
const storedTheme = localStorage.getItem(storageKey);
const theme = storedTheme === "light" || storedTheme === "dark"
    ? storedTheme
    : window.matchMedia("(prefers-color-scheme: dark)").matches
        ? "dark"
        : "light";

document.documentElement.dataset.theme = theme;
