/*
 * Blazor Design System: the embedded view and forms. This library's own file (MIT).
 *
 * embed.js, copied unchanged from the iStandUK DITA plugin, decides whether the page is in
 * the embedded view (framed, opened with ?embed=1) and keeps embed=1 on links. The plugin's
 * pages have no forms to speak of; a Blazor app's pages do, and a submitted form would bring
 * the header and footer back inside the frame:
 *   - a GET form replaces the address's query string with its own fields;
 *   - a POST form with an action attribute posts to that address, which has no embed=1.
 * This file, loaded straight after embed.js, carries embed=1 through both. It also puts the
 * class back when Blazor's enhanced navigation resets the attributes of <html> to the
 * server's, which do not have it.
 *
 * It does nothing unless embed.js has put the page in the embedded view.
 */
(function () {
  'use strict';
  var root = document.documentElement;

  function embedded() {
    return /(^|\s)app-embed(\s|$)/.test(root.className);
  }

  function asked() {
    return new URLSearchParams(window.location.search).get('embed') === '1';
  }

  if (!embedded()) return;

  document.addEventListener('submit', function (event) {
    var form = event.target;
    if (!form || form.tagName !== 'FORM' || !embedded()) return;
    var button = event.submitter || null;

    var target = (button && button.getAttribute('formtarget')) || form.getAttribute('target');
    if (target && target !== '_self') return;

    var overridden = !!(button && button.hasAttribute('formaction'));
    var action = overridden ? button.getAttribute('formaction') : form.getAttribute('action');
    var url;
    try {
      url = new URL(action || window.location.href, document.baseURI);
    } catch (e) {
      return;
    }
    if (url.origin !== window.location.origin) return;

    var method = ((button && button.getAttribute('formmethod')) || form.getAttribute('method') || 'get').toLowerCase();
    if (method === 'post') {
      url.searchParams.set('embed', '1');
      if (overridden) {
        button.setAttribute('formaction', url.href);
      } else {
        form.setAttribute('action', url.href);
      }
    } else if (method === 'get' && !form.querySelector('input[name="embed"]')) {
      var field = document.createElement('input');
      field.type = 'hidden';
      field.name = 'embed';
      field.value = '1';
      form.appendChild(field);
    }
  }, true);

  if (window.MutationObserver) {
    new MutationObserver(function () {
      if (!embedded() && asked()) root.className += ' app-embed';
    }).observe(root, { attributes: true, attributeFilter: ['class'] });
  }
})();
