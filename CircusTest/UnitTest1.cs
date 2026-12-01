using Microsoft.VisualStudio.TestTools.UnitTesting;
using MurzayanovCircus;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CircusTest
{
    [TestClass]
    public class CircusTest
    {
        private List<Activities> _activities;
        private DateTime _now;
        private EventsViewModel _viewModel;

        [TestInitialize]
        public void Setup()
        {
            _now = new DateTime(2026, 11, 10, 12, 0, 0); // Фиксированное время
            _viewModel = new EventsViewModel();

            // Создаем справочники (Сущности БД)
            var rehearsalType = new EventType { ID = 1, Name = "Репетиции" };
            var performanceType = new EventType { ID = 2, Name = "Выступления" };

            var travel1 = new Travels { Address = "ул. Ленина, 1" };
            var travel2 = new Travels { Address = "пр. Победы, 5" };

            var pastEvent = new Events { ID = 1, EventTypeID = 1, EventType = rehearsalType, StartTime = _now.AddDays(-1), Duration = 60, Travels = travel1 };
            var futureShortEvent = new Events { ID = 2, EventTypeID = 2, EventType = performanceType, StartTime = _now.AddDays(1), Duration = 30, Travels = travel2 };
            var futureLongEvent = new Events { ID = 3, EventTypeID = 2, EventType = performanceType, StartTime = _now.AddHours(2), Duration = 120, Travels = travel1 };

            var actorIvanov = new Staff { Surname = "Иванов", Name = "Иван" };
            var actorPetrov = new Staff { Surname = "Петров", Name = "Пётр" };
            var tiger = new Animals { Name = "Симба" };
            var ring = new Equipment { Name = "Обруч" };

            // Имитируем наполнение таблицы Activities из БД
            _activities = new List<Activities>
            {
                new Activities {EventID = 1, Events = pastEvent, Staff = actorIvanov },
                new Activities { EventID = 2, Events = futureShortEvent, Staff = actorPetrov },
                new Activities { EventID = 2, Events = futureShortEvent, Animals = tiger },
                new Activities { EventID = 3, Events = futureLongEvent, Staff = actorIvanov },
                new Activities { EventID = 3, Events = futureLongEvent, Staff = actorPetrov },
                new Activities { EventID = 3, Events = futureLongEvent, Equipment = ring }
            };
        }

        [TestMethod]
        public void FilterType_WhenRehearsalsSelected_ReturnsOnlyRehearsals()
        {
            _viewModel.FilterTypeIndex = 1; // Репетиции

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Репетиции", result[0].EventTypeName);
        }

        [TestMethod]
        public void FilterTime_WhenUpcomingSelected_ReturnsOnlyFutureEvents()
        {
            _viewModel.FilterTimeIndex = 1; // Предстоящие

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(2, result.Count, "Должно быть 2 предстоящих события");
            Assert.IsTrue(result.All(r => r.StartTime >= _now));
        }

        [TestMethod]
        public void FilterTime_WhenPastSelected_ReturnsOnlyPastEvents()
        {
            _viewModel.FilterTimeIndex = 2; // Прошедшие

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(1, result.Count, "Должно быть 1 прошедшее событие");
            Assert.IsTrue(result.All(r => r.StartTime < _now));
        }

        [TestMethod]
        public void Search_ByActorSurname_ReturnsCorrectCount()
        {
            _viewModel.SearchText = "иван"; // Регистронезависимый поиск

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(2, result.Count, "Иванов участвует в двух событиях");
        }

        [TestMethod]
        public void Search_ByAnimalName_ReturnsCorrectCount()
        {
            _viewModel.SearchText = "Симба";

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2, result[0].EventID);
        }

        [TestMethod]
        public void Sort_ByDurationAscending_ReturnsShortestFirst()
        {
            _viewModel.SortIndex = 1; // По длительности по возрастанию

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(30, result[0].Duration, "Первым должно быть самое короткое событие (30 мин)");
            Assert.AreEqual(120, result[2].Duration, "Последним должно быть самое длинное (120 мин)");
        }

        [TestMethod]
        public void Sort_ByActorsCountDescending_ReturnsMostActorsFirst()
        {
            _viewModel.SortIndex = 4; // По числу артистов по убыванию

            var result = _viewModel.ProcessActivities(_activities, _now);

            Assert.AreEqual(3, result[0].EventID, "Первым должно идти событие №3, там больше всего артистов");
            Assert.AreEqual(2, result[0].ActorsList.Count);
        }

        [TestMethod]
        public void CanModifyEvent_WithFutureDate_ReturnsTrue()
        {
            DateTime futureEventTime = _now.AddHours(1);

            bool result = _viewModel.CanModifyEvent(futureEventTime, _now);

            Assert.IsTrue(result, "Будущие события должно быть разрешено изменять или удалять.");
        }

        [TestMethod]
        public void CanModifyEvent_WithPastDate_ReturnsFalse()
        {
            DateTime pastEventTime = _now.AddHours(-1);

            bool result = _viewModel.CanModifyEvent(pastEventTime, _now);

            Assert.IsFalse(result, "Прошедшие события запрещено удалять или редактировать.");
        }
    }
}
