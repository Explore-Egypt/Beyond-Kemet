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
