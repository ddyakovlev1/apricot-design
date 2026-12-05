# Навигация сайта

Боковое меню из web-portfolio: логотип сверху, список разделов с маркерами `[+]` / `[-]`, подпись версии внизу.

```html
<div class="ap-layout">
  <aside class="ap-sidebar">
    <a class="ap-logo" href="#">prototype</a>
    <ul class="ap-nav">
      <li><a href="#apps" aria-current="page">Apps</a></li>
      <li><a href="#web">Web</a></li>
    </ul>
    <div class="ap-sidebar-foot">v0.1</div>
  </aside>
  <main class="ap-content">…</main>
</div>
```

- Маркеры добавляет CSS: `[+]` у обычного пункта, `[-]` у текущего (`aria-current="page"`). В разметке — только название.
- Обычный пункт — `ink-2`, текущий — `ink` 500, наведение — фон `surface-2`.
- Сайдбар `sidebar-w` 240 px с линией `line` справа; на экранах уже 720 px меню уходит наверх в одну строку, подпись версии прячется.
- Разделы можно переключать без JavaScript через `:target`, как в web-portfolio.
