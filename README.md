# Бумажный Покет (Paper Pocket)

Скин на Покета (Pocket) для Deadlock: белая бумага, оригами, красный шарф, красные эффекты способностей и русская озвучка.

![Бумажный Покет](preview.jpg)

## Четыре версии
| Версия | Озвучка | Установщик | Архив |
|---|---|---|---|
| Белый, красный шарф и красные эффекты | русская | [exe](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_Setup_v14.exe) | [zip](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_White_Voice.zip) |
| Белый, красный шарф и красные эффекты | родная из игры | [exe](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_Setup_White_NoVoice.exe) | [zip](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_White_NoVoice.zip) |
| Оригинальные цвета, родные эффекты | русская | [exe](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_Setup_Original_Voice.exe) | [zip](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_Original_Voice.zip) |
| Оригинальные цвета, родные эффекты | родная из игры | [exe](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_Setup_Original_NoVoice.exe) | [zip](https://github.com/bz2223/paper-pocket-deadlock/raw/main/PaperPocket_Original_NoVoice.zip) |

Нужна только одна версия: они заменяют одни и те же файлы. Установщик сам заменит ту, что стояла раньше.

![Оригинальные цвета](preview_original.jpg)

## Установка через exe
1. Скачай установщик нужной версии и закрой Deadlock.
2. Запусти файл. Игру он находит сам, если нет, укажи папку через «Обзор».
3. Нажми «Установить» и выбирай Покета в игре.

Windows может показать синее окно SmartScreen, потому что у файла нет платной подписи: «Подробнее» → «Выполнить в любом случае».

## Установка из архива
Закрой игру и положи `pak12_dir.vpk` из архива в `game\citadel\addons`. Подробности в `README.txt` внутри архива.

## Удаление
Запусти любой из установщиков и нажми «Удалить скин». Другие моды и настройки игры не затрагиваются.

## Что делает установщик
Кладёт один файл `pakNN_dir.vpk` в `game\citadel\addons` под свободным номером. Если моды в игре ещё не включены, добавляет строки в `gameinfo.gi` и сохраняет копию старого файла. Исходник лежит в папке `src`.

## Важно
Это неофициальный фанатский мод. Персонаж и исходные материалы игры принадлежат Valve. Реплики сгенерированы в ElevenLabs придуманным голосом, это не голос актёра игры.
