/*
 * Initialises GOV.UK Frontend's own script for pages that have no Blazor connection:
 * the service navigation menu, conditional reveals on radios and checkboxes, error summary
 * and notification banner focus, the skip link and button behaviour.
 *
 * Load it as a module:  <script type="module" src=".../js/govuk-init.js"></script>
 * It is a file, not an inline script, so pages can carry a strict Content-Security-Policy.
 *
 * Which components. Not `initAll()`: this library's Accordion, Tabs, Character count and
 * Password input are driven by Blazor event handlers and still carry a `data-module`
 * attribute, so GOV.UK Frontend would rebuild their markup underneath Blazor. Only the
 * components listed in `components` below are handed to GOV.UK Frontend.
 *
 * Blazor enhanced navigation. blazor.web.js fetches the next page and patches the DOM in
 * place, so this module runs once per full page load and must initialise again after each
 * patch. The patch also removes what GOV.UK Frontend added to an element it kept (the
 * `data-govuk-*-init` marker, `aria-expanded`, `hidden` and so on) while the event
 * listeners stay attached. Initialising such an element again would attach a second set
 * of listeners, so it is first swapped for a clean copy of itself.
 */
import {
  Button,
  Checkboxes,
  ErrorSummary,
  NotificationBanner,
  Radios,
  ServiceNavigation,
  SkipLink,
  createAll
} from './govuk-frontend.min.js';

const components = [
  Button,
  Checkboxes,
  ErrorSummary,
  NotificationBanner,
  Radios,
  ServiceNavigation,
  SkipLink
];

/** Root elements this module has handed to GOV.UK Frontend. */
const initialised = new WeakSet();

function onError(error) {
  // An element that kept its marker is already working; that is not an error here.
  if (error && error.name === 'InitError') return;
  console.error(error);
}

function enhance() {
  // The page template's inline snippet, done here so no inline script is needed.
  // Module scripts only run in browsers GOV.UK Frontend supports.
  document.body.classList.add('js-enabled', 'govuk-frontend-supported');

  for (const Component of components) {
    const selector = `[data-module="${Component.moduleName}"]`;
    const marker = `data-${Component.moduleName}-init`;

    for (const $root of document.querySelectorAll(selector)) {
      if ($root.isConnected && initialised.has($root) && !$root.hasAttribute(marker)) {
        $root.replaceWith($root.cloneNode(true));
      }
    }

    createAll(Component, undefined, { onError });

    for (const $root of document.querySelectorAll(selector)) {
      if ($root.hasAttribute(marker)) initialised.add($root);
    }
  }
}

enhance();

// `Blazor` exists only when blazor.web.js is on the page, and may start after this module.
function listenForEnhancedNavigation() {
  if (window.Blazor && typeof window.Blazor.addEventListener === 'function') {
    window.Blazor.addEventListener('enhancedload', enhance);
    return true;
  }
  return false;
}

if (!listenForEnhancedNavigation()) {
  window.addEventListener('load', listenForEnhancedNavigation, { once: true });
}
