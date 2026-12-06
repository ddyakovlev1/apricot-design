# Apricot

Общая дизайн-система для всех моих приложений и сайтов: десктопных утилит, веба и всего, что появится дальше. В ней **два стиля** с одними и теми же компонентами, именами токенов и разметкой (классы `ap-*`). Отличается только внешний вид.

**Тип · Стек · Статус:** дизайн-система · CSS-токены, C#/WinForms, JSON, HTML-примеры · в работе.

**Живая страница с примерами:** [apricot-design.ddyakovlev1.workers.dev](https://apricot-design.ddyakovlev1.workers.dev/examples/) — галерея компонентов в обоих стилях, всегда в актуальной версии из этого репозитория.

## Что умеет

- Два готовых стиля с общими компонентами и разметкой: **Black Oranje** (десктоп) и **Minimalizm** (сайты и документация).
- Токены в трёх форматах: `tokens.css` для веба, `Tokens.cs` для C#/WinForms, `tokens.json` для остального.
- Готовые CSS-компоненты (`ap-*`), правила по каждому компоненту и живые HTML-примеры.
- Скилл и `AGENTS.md` для AI-агентов: как выбрать стиль и собрать интерфейс без самодельных цветов.

## Black Oranje

**Тёмный, спокойный, в духе Apple.** Нейтральные серые поверхности, мягкие тени, крупные скругления, системный шрифт без засечек. Оранжевый появляется только там, где что-то включено, выбрано или в фокусе, и на одной главной кнопке экрана. Иконки Lucide с линией 1.75, анимации мягкие.

- Фон `#0f0f10`, карточки `#1c1c1e`, контролы `#2c2c2e`, акцент `#ff7a1a`.
- Папка: [`styles/black-oranje/`](styles/black-oranje) · правила: [`DESIGN.md`](styles/black-oranje/DESIGN.md)
- Когда брать: десктопные утилиты и окна настроек, где нужен «родной» вид (SubTray, SimpleScreenshot, IPTray).

## Minimalizm

**Тёмный, строгий, «терминальный»**, по мотивам [opencode.ai](https://opencode.ai) и [web-portfolio](https://github.com/ddyakovlev1/web-portfolio). Один моноширинный шрифт IBM Plex Mono, прямые углы, тонкие рамки вместо теней. Цвета почти нет: активное состояние — светлая инверсия (светлая заливка, тёмный текст). Маркеры `[+]` / `[-]` в навигации, строки команд с кнопкой «Копировать». Иконки Lucide с линией 1.5 и прямыми концами.

- Фон `#0c0c0c`, блоки `#111111`, рамки `#232323` / `#333333`, текст `#ededed` / `#8f8f8f`.
- Папка: [`styles/minimalizm/`](styles/minimalizm) · правила: [`DESIGN.md`](styles/minimalizm/DESIGN.md)
- Когда брать: сайты, портфолио, документация, инструменты для разработчиков.

## Для AI-моделей: как делать интерфейс

1. Узнай, какой стиль нужен: **Black Oranje** или **Minimalizm**. Если не сказали — спроси. Если спросить нельзя: десктоп → Black Oranje, сайт → Minimalizm.
2. Прочитай `styles/<стиль>/DESIGN.md`. Там все правила и раздел «Правила для AI-моделей».
3. Значения бери из `styles/<стиль>/tokens/`. Никаких своих цветов и чисел.
   - веб: `tokens/tokens.css`, затем `components/apricot.css` (классы `ap-*`);
   - C#/WinForms: `tokens/Tokens.cs` (пространства имён `Apricot` и `Apricot.Minimalizm`);
   - другое: `tokens/tokens.json`.
4. Перед каждым компонентом прочитай `styles/<стиль>/components/<Имя>.md`, а разметку подсмотри в [`examples/`](examples) — она общая для обоих стилей.
5. Весь текст интерфейса — на русском: коротко, действия глаголами.

Готовые фразы для запроса:

> Сделай интерфейс по дизайн-системе Apricot, стиль Black Oranje: https://github.com/ddyakovlev1/apricot-design — прочитай styles/black-oranje/DESIGN.md и используй токены из styles/black-oranje/tokens.

> Сделай интерфейс по дизайн-системе Apricot, стиль Minimalizm: https://github.com/ddyakovlev1/apricot-design — прочитай styles/minimalizm/DESIGN.md и используй токены из styles/minimalizm/tokens.

## Что внутри

| Путь | Что это |
| --- | --- |
| [`DESIGN.md`](DESIGN.md) | Общие правила для обоих стилей и как выбрать стиль |
| `styles/<стиль>/DESIGN.md` | Все правила стиля |
| `styles/<стиль>/tokens/` | Значения: `tokens.json`, `tokens.css`, `Tokens.cs` |
| `styles/<стиль>/components/apricot.css` | Готовые стили компонентов для веба (классы `ap-*`) |
| `styles/<стиль>/components/*.md` | Правила по каждому компоненту |
| [`examples/`](examples) | Живые HTML-примеры для обоих стилей ([галерея](examples/index.html), стиль выбирается переключателем или `?style=`) |
| [`skill/apricot-design/SKILL.md`](skill/apricot-design/SKILL.md) | Скилл для AI-агентов (OpenCode, Claude) |
| [`AGENTS.md`](AGENTS.md) | Короткая инструкция для агентов |
| [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml), [`wrangler.jsonc`](wrangler.jsonc) | Выкладка примеров на Cloudflare при каждом пуше в `main` |

## Как это устроено

```
DESIGN.md (общие правила и выбор стиля)
   └─ styles/<стиль>/DESIGN.md        правила стиля
        ├─ tokens/                    tokens.css, Tokens.cs, tokens.json
        ├─ components/apricot.css     готовые классы ap-*
        ├─ components/<Имя>.md        правила компонента
        └─ examples/                  живые HTML-примеры
```

- Источник правды — `styles/<стиль>/tokens/`; компоненты используют только токены, без hex-значений.
- `examples/` общие для обоих стилей: стиль переключается в галерее или параметром `?style=`.
- Скилл `skill/apricot-design/SKILL.md` и `AGENTS.md` описывают процесс для AI-агентов.

## Где лежат данные

- Данных и секретов нет: репозиторий хранит только токены, компоненты, правила и примеры.
- Источник значений — `styles/<стиль>/tokens/`; свои цвета и числа в компоненты не добавляются.

## Общее для обоих стилей

- Только тёмная тема. Только токены, никаких hex в компонентах.
- Акцент — только для «включено / выбрано / фокус» и одной главной кнопки на экран.
- Итоговые суммы денег — зелёные (`success`).
- Иконки только Lucide, 16 / 20 / 24 px. Никаких ▲▼×✓ вместо иконок.
- Всё, что меняет состояние, анимируется; линейных анимаций нет.
- Контекстные кнопки и столбцы показываются, только когда нужны. Окно по ширине содержимого.

## Как подключить

- **Веб:** скопируй `styles/<стиль>/tokens/tokens.css` и `styles/<стиль>/components/apricot.css` в проект, используй классы `ap-*`.
- **C#/WinForms:** подключи `styles/<стиль>/tokens/Tokens.cs` (пространства имён `Apricot` и `Apricot.Minimalizm`).
- **Другое:** возьми `styles/<стиль>/tokens/tokens.json`.
- **Посмотреть примеры:** открой `examples/index.html` и переключи стиль вверху справа.
- **AI-агентам:** используй `skill/apricot-design/SKILL.md` и `AGENTS.md`.

## Где посмотреть

- **Онлайн:** [apricot-design.ddyakovlev1.workers.dev](https://apricot-design.ddyakovlev1.workers.dev/examples/) — та же галерея `examples/`. Выкладывается на Cloudflare автоматически при каждом пуше в `main` ([workflow](.github/workflows/deploy.yml)).
- **Локально:** скачай репозиторий и открой `examples/index.html`. Вверху справа — переключатель Black Oranje / Minimalizm.

Иконки Lucide распространяются по лицензии ISC, шрифт IBM Plex Mono — по лицензии SIL OFL.
