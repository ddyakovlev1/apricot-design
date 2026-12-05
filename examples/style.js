// Apricot: подключает стиль для примеров. Стиль выбирается параметром ?style=black-oranje | ?style=minimalizm
// (по умолчанию Black Oranje). Подключайте этот файл в <head> обычным <script>, без defer.
(function () {
  var STYLES = { 'black-oranje': 'Black Oranje', 'minimalizm': 'Minimalizm' };
  var q = new URLSearchParams(location.search).get('style');
  var id = STYLES[q] ? q : 'black-oranje';
  window.APRICOT_STYLE = { id: id, name: STYLES[id], all: STYLES };
  var base = '../styles/' + id + '/';
  document.write('<link rel="stylesheet" href="' + base + 'tokens/tokens.css">' +
                 '<link rel="stylesheet" href="' + base + 'components/apricot.css">');
  document.documentElement.setAttribute('data-style', id);
})();
