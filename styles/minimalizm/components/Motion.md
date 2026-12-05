# Анимации

Короткие и спокойные. Ничего не сжимается и не пружинит: меняются фон, рамка и положение.

| Что | Длительность | Кривая | Как в коде |
| --- | --- | --- | --- |
| Наведение и нажатие | `duration-hover` 120 мс | `ease-out` | смена `background` / `border-color` |
| Чекбокс и радио | `duration-check` 120 мс | `ease-out` | уже в `ap-check` |
| Свитч: заливка и квадратик | `duration-track` / `duration-switch` 160 мс | `ease-out` / `ease-switch` | уже в `ap-switch` |
| Появление и уход | `duration-appear` 200 мс | `ease-out` | `ap-appear` / `ap-disappear` (проявление со сдвигом 2 px) |
| Переворот стрелки | `duration-flip` 240 мс | `ease-in-out` | `ap-sort-arrow` + `is-down` |
| Оборот «Сбросить» | `duration-spin` 500 мс | `ease-in-out` | `ap-spin` на `<svg>` |

- Никогда не `linear`. «Сбросить» срабатывает сразу, кнопка уходит после оборота; из DOM — по `animationend`.
- `prefers-reduced-motion: reduce` делает всё мгновенным.
