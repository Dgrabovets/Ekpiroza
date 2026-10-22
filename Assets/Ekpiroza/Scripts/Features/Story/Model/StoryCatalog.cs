using System;
using System.Collections.Generic;

namespace Ekpiroza
{

/// <summary>
/// Тексты листов «Играть», «Об игре» и «Об авторе»
/// </summary>
public static class StoryCatalog
{
    #region Public Methods

    /// <summary>
    /// Возвращает заголовок, подзаголовок и блоки для экрана
    /// </summary>
    /// <param name="screen">Экран истории</param>
    /// <returns>Заголовок, подзаголовок и блоки</returns>
    public static (string Title, string Lead, IReadOnlyList<StorySection> Sections) For(MenuScreen screen)
    {
        switch (screen)
        {
            case MenuScreen.Play:
                return (
                    "Скоро откроется",
                    "Дверь закрыта",
                    new[]
                    {
                        new StorySection(
                            "Пока",
                            "За этой кнопкой ещё нет сцены. Она стоит на месте и делает вид, что очень занята."),
                        new StorySection(
                            "Рядом",
                            "Два других листа и настройки уже можно трогать. Окно, звук и размер букв от этого не станут городом, зато станут честными.")
                    });
            case MenuScreen.AboutGame:
                return (
                    "Об игре",
                    "Город будет захвачен",
                    new[]
                    {
                        new StorySection(
                            "Город",
                            "Север идёт войной, полис падёт. Спасти его нельзя. Можно выбрать, как жить: присоединиться, обороняться, договориться, предать или бежать."),
                        new StorySection(
                            "Игра",
                            "Диалоговая ролевая игра об одном полисе. Разговоры, осмотр и проверки. Привычного боя нет."),
                        new StorySection(
                            "Диплом",
                            "Прототип выпускной работы. Персонаж подстраивается под сюжет, который идёт сам и не ждёт героя."),
                        new StorySection(
                            "Сноска",
                            "Меню уже можно потрогать. Оно не кусается: только подсвечивается и чуть отъезжает в сторону.")
                    });
            case MenuScreen.AboutAuthor:
                return (
                    "Об авторе",
                    "Кто собирает прототип",
                    new[]
                    {
                        new StorySection(
                            "Автор",
                            "Данила Грабовец. Код, системы и этот прототип."),
                        new StorySection(
                            "Сюжет",
                            "Сценарий пишет брат. Список персонажей ещё черновик и не зафиксирован в игре."),
                        new StorySection(
                            "Тема",
                            "Разработка встраиваемого модуля адаптации персонажа к автономному сюжету компьютерной игры."),
                        new StorySection(
                            "Сейчас",
                            "Сначала меню и настройки. Город, дни и разговоры — следующая часть.")
                    });
            default:
                throw new ArgumentOutOfRangeException(nameof(screen));
        }
    }

    #endregion Public Methods
}
}
