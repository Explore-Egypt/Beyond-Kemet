// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("error", (event) => {
  const image = event.target;
  if (!(image instanceof HTMLImageElement)) return;

  if (image.classList.contains("destination-image")) {
    image.hidden = true;
    const fallback = image.nextElementSibling;
    if (fallback instanceof HTMLElement) fallback.classList.add("is-visible");
  }

  if (image.classList.contains("travel-hero-image")) image.hidden = true;

  if (image.classList.contains("about-team-photo")) {
    image.hidden = true;
    const fallback = image.nextElementSibling;
    if (fallback instanceof HTMLElement) fallback.classList.add("is-visible");
  }
}, true);

document.addEventListener("click", (event) => {
  if (!(event.target instanceof Element)) return;
  const button = event.target.closest("[data-back-button]");
  if (!button) return;

  const fallbackUrl = button.dataset.fallbackUrl || "/";
  try {
    const previousPage = document.referrer ? new URL(document.referrer) : null;
    if (previousPage && previousPage.origin === window.location.origin && window.history.length > 1) {
      window.history.back();
      return;
    }
  } catch {
    // Use the in-app fallback when the previous URL is unavailable or invalid.
  }

  window.location.assign(fallbackUrl);
});
