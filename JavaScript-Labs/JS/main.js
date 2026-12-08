(() => {
  const nav = document.querySelector("#navigation");
  const menu = document.querySelector(".menu");
  const header = document.querySelector(".header");
  const topLink = document.querySelector(".back-top");
  const sections = Array.from(document.querySelectorAll("main > section[id]"));
  if (!nav || !menu || !header || !topLink || !sections.length) return;

  const mobile = window.matchMedia("(max-width: 55rem)");
  const anchors = Array.from(nav.querySelectorAll('a[href^="#"]'));

  function setMenu(open) {
    menu.hidden = !mobile.matches;
    nav.hidden = mobile.matches && !open;
    menu.setAttribute("aria-expanded", String(mobile.matches && open));
  }

  function focusSection(section) {
    if (!section) return;
    section.tabIndex = -1;
    section.focus({ preventScroll: true });
  }

  menu.addEventListener("click", () => setMenu(nav.hidden));
  mobile.addEventListener("change", () => {
    const focusedNav = nav.contains(document.activeElement);
    const focusedMenu = document.activeElement === menu;
    setMenu(false);
    if (mobile.matches && focusedNav) menu.focus();
    if (!mobile.matches && focusedMenu) anchors[0]?.focus();
  });
  nav.addEventListener("click", (event) => {
    const link = event.target.closest("a");
    if (!link || !mobile.matches) return;
    setMenu(false);
    if (anchors.includes(link)) focusSection(document.getElementById(link.hash.slice(1)));
    else menu.focus();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && mobile.matches && !nav.hidden) {
      setMenu(false);
      menu.focus();
    }
  });
  topLink.addEventListener("click", () => focusSection(sections[0]));
  setMenu(false);

  // One animation frame keeps the active anchor and back-to-top state in sync.
  let queued = false;
  function updateNavigation() {
    queued = false;
    const readingLine = header.getBoundingClientRect().bottom + Math.min(100, innerHeight * 0.15);
    const atPageEnd = window.scrollY > 0 && window.scrollY + innerHeight >= document.documentElement.scrollHeight - 2;
    const visibleSection = sections.filter(section => section.getBoundingClientRect().top <= readingLine).at(-1);
    const current = atPageEnd ? sections.at(-1) : visibleSection || sections[0];
    for (const anchor of anchors) {
      if (anchor.hash === "#" + current.id) anchor.setAttribute("aria-current", "location");
      else anchor.removeAttribute("aria-current");
    }
    topLink.hidden = window.scrollY < 460;
  }
  function scheduleNavigation() {
    if (queued) return;
    queued = true;
    window.requestAnimationFrame(updateNavigation);
  }
  window.addEventListener("scroll", scheduleNavigation, { passive: true });
  window.addEventListener("resize", scheduleNavigation);
  window.addEventListener("load", scheduleNavigation, { once: true });
  updateNavigation();

  // Sections are visible without scripts. The observer only adds a brief animation.
  if ("IntersectionObserver" in window && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
    const observer = new IntersectionObserver((entries) => {
      for (const entry of entries) {
        if (!entry.isIntersecting) continue;
        entry.target.classList.add("appeared");
        observer.unobserve(entry.target);
      }
    });
    sections.slice(1).forEach(section => observer.observe(section));
  }
})();
