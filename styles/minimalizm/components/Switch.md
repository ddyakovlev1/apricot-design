# Свитч

Прямоугольник 40×22 в рамке `control-border` с квадратиком 14 px. Выключен — заливка `track-off`, серый квадратик `knob` слева. Включён — светлая заливка `accent`, тёмный квадратик `on-accent` справа.

- Состояние читается и по заливке (инверсия), и по положению квадратика.
- Движение: квадратик — `duration-switch` 160 мс, заливка — `duration-track` 160 мс.
- Разметка та же, что в Black Oranje: `<label class="ap-check"><span class="ap-switch"><input type="checkbox" role="switch"><span class="track"></span></span> Подпись</label>`.
- Только для мгновенного действия; подпись говорит, что включается.
