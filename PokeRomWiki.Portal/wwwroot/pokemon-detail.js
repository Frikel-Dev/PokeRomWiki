const scrollStoragePrefix = "pokeromwiki-pokemon-detail-scroll-v2";
const detailLinkSelector = ".pokemon-detail-route-link";
let navigationListenerAttached = false;

export function initializePokemonDetail() {
    if ("scrollRestoration" in history) {
        history.scrollRestoration = "manual";
    }

    const copyButton = document.querySelector("[data-pokedex-number]");
    const copyStatus = document.querySelector("[data-pokedex-copy-status]");

    if (copyButton && copyStatus && !copyButton.dataset.copyHandlerAttached) {
        copyButton.dataset.copyHandlerAttached = "true";
        copyButton.addEventListener("click", async () => {
            const number = copyButton.dataset.pokedexNumber;

            if (!number) {
                throw new Error("The Pokédex number is missing.");
            }

            try {
                if (!navigator.clipboard?.writeText) {
                    throw new Error("Clipboard access is unavailable.");
                }

                await navigator.clipboard.writeText(number);
                copyStatus.textContent = `Copiado: ${number}`;
            } catch (error) {
                console.error("Could not copy the Pokédex number.", error);
                copyStatus.textContent = "El navegador no permitió copiar el número.";
            }
        });
    }

    if (!navigationListenerAttached) {
        document.addEventListener("click", rememberPokemonDetailScroll, true);
        navigationListenerAttached = true;
    }

    restorePokemonDetailScroll();
}

export function restorePokemonDetailScroll() {
    const storageKey = `${scrollStoragePrefix}:${window.location.pathname}`;
    const savedScrollPosition = sessionStorage.getItem(storageKey);

    if (savedScrollPosition === null) {
        return;
    }

    sessionStorage.removeItem(storageKey);
    const savedPosition = JSON.parse(savedScrollPosition);

    if (!savedPosition
        || typeof savedPosition !== "object"
        || !Number.isFinite(savedPosition.scrollY)
        || savedPosition.scrollY < 0
        || (savedPosition.bottomOffset !== null
            && (!Number.isFinite(savedPosition.bottomOffset) || savedPosition.bottomOffset < 0))) {
        throw new Error("The saved Pokémon detail scroll position is invalid.");
    }

    requestAnimationFrame(() => {
        requestAnimationFrame(() => {
            const maxScroll = Math.max(0, document.documentElement.scrollHeight - window.innerHeight);
            const scrollPosition = savedPosition.bottomOffset === null
                ? Math.min(savedPosition.scrollY, maxScroll)
                : Math.max(0, maxScroll - savedPosition.bottomOffset);

            window.scrollTo({ top: scrollPosition, behavior: "instant" });
        });
    });
}

function rememberPokemonDetailScroll(event) {
    if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) {
        return;
    }

    const target = event.target;
    if (!(target instanceof Element)) {
        return;
    }

    const link = target.closest(detailLinkSelector);
    if (!link) {
        return;
    }

    if (link.pathname === window.location.pathname) {
        return;
    }

    const storageKey = `${scrollStoragePrefix}:${link.pathname}`;
    const maxScroll = Math.max(0, document.documentElement.scrollHeight - window.innerHeight);
    const bottomDistance = maxScroll - window.scrollY;
    const bottomOffset = maxScroll > 24 && bottomDistance <= 24 ? bottomDistance : null;

    sessionStorage.setItem(storageKey, JSON.stringify({
        scrollY: window.scrollY,
        bottomOffset
    }));
}
