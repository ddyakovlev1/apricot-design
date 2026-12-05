# Строка команды

Команда установки или запуска с кнопкой копирования, как на opencode.ai.

```html
<div class="ap-tabs" role="tablist">
  <button role="tab" aria-selected="true">curl</button>
  <button role="tab" aria-selected="false">npm</button>
</div>
<div class="ap-cmd">
  <span class="prompt">$</span>
  <code>npm i -g example</code>
  <button class="ap-btn">Копировать</button>
</div>
```

- Рамка `line-strong`, фон `surface`, высота 40, текст 13 px.
- Знак `$` — `ink-3`, не выделяется и не копируется.
- Кнопка «Копировать» — без рамки, `ink-2`; после нажатия на 1.5 с пишет «Скопировано».
- Длинная команда обрезается многоточием, копируется целиком.
- Несколько вариантов (curl / npm / brew) — вкладки `ap-tabs` над строкой; выбранная — `ink` с подчёркиванием.
