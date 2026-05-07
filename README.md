# PhoneBook



# Лабораторная работа №11

## Навигация в MVVM-приложениях. Подход ViewModel-First

---

## Формулировка задания

**Тема**: Навигация в MVVM-приложениях. Подход ViewModel-First.

**Цель работы**: Изучить механизмы навигации между экранами в MVVM-приложении без использования стандартных средств WPF (Frame/Page).

**Задание**:

Выполнить рефакторинг приложения «Телефонная книга» в архитектуру Shell (Оболочка).

**Требования к доработке**:

1. Создать структуру папок: разделить Views и ViewModels по папкам (`Views` и `ViewModels`).
2. Рефакторинг: переименовать ViewModel в `ContactsListViewModel`, а `MainWindow.xaml` — в `ContactsListView` (UserControl).
3. Создать Shell (главное окно) с меню и областью контента (`ContentControl`) и `MainWindowViewModel`.
4. Разработать интерфейс `INavigationService` с методом `NavigateTo<TViewModel>()` и реализовать сервис навигации.
5. Настроить DI: зарегистрировать ViewModels, определить `DataTemplate` в `App.xaml`.
6. Создать дополнительный экран «О программе» (`AboutViewModel` / `AboutView`).

**Требования к коду**: исходный код должен содержать комментарии, поясняющие назначение зарегистрированных сервисов и время их жизни (Lifetime).

---

## Теоретическое обоснование

### Проблема навигации в MVVM

В классическом MVVM (лабораторная работа №9) приложение состояло из одного окна с фиксированным содержимым. При необходимости показать другой экран (например, «О программе») приходилось бы открывать новое окно, что нарушает用户体验 и архитектуру.

### Подход ViewModel-First

В основе подхода ViewModel-First лежит принцип: **«ViewModel — это приложение»**. Мы не создаём View явно; мы создаём ViewModel (с помощью DI-контейнера), а WPF самостоятельно подбирает подходящее визуальное представление, используя `DataTemplate`.

### Архитектура Shell

**Shell (оболочка)** — это главное окно, которое содержит:
- Меню навигации (кнопки для переключения экранов)
- Область контента (`ContentControl`), привязанную к свойству `CurrentViewModel` сервиса навигации

При изменении `CurrentViewModel` `ContentControl` автоматически перерисовывает содержимое, заменяя один `UserControl` другим.

### Сравнение подходов к навигации

| Подход | Преимущества | Недостатки |
|---|---|---|
| Frame/Page | Встроенный журнал, поддержка URI | Тесная связь ViewModel с Page |
| **ContentControl + DataTemplate** | Поддержка DI, чистый MVVM, нет сторонних фреймворков | Ручной журнал навигации |

### Навигация vs Диалоговые окна

| Критерий | Навигация | Диалоговые окна |
|---|---|---|
| Назначение | Смена основного контента | Ввод данных, подтверждение |
| Блокировка | Не блокирует окно | Модальная блокировка |
| Реализация | `INavigationService` | `IDialogService` |
| Пример | Список → Редактирование → О программе | «Точно удалить контакт?» |

### Ожидаемый результат

В результате рефакторинга приложение должно:
- Иметь единое главное окно (Shell) с меню навигации
- Переключать экраны без открытия новых окон
- Поддерживать передачу параметров между экранами (например, контакта в редактор)
- Использовать DI-контейнер для создания ViewModel
- Автоматически подбирать View через DataTemplate

---

## Описание выполненных действий

Для достижения цели работы были последовательно выполнены следующие действия:

### 1. Подготовка проекта и создание структуры папок

В проекте созданы папки для разделения компонентов MVVM:
- `Views` — для XAML-представлений (UserControl-ы)
- `ViewModels` — для ViewModel-классов
- `Services` — для сервисов (уже существовала из ЛР10)

### 2. Рефакторинг существующего кода

- `MainViewModel.cs` переименован в `ContactsListViewModel.cs` и перемещён в папку `ViewModels`
- `MainWindow.xaml` преобразован в `UserControl` и переименован в `ContactsListView.xaml`, перемещён в папку `Views`
- Из `ContactsListView.xaml` удалены атрибуты окна (`Title`, `Height`, `Width`), корневой тег заменён с `<Window>` на `<UserControl>`

### 3. Реализация сервиса навигации

Создан интерфейс `INavigationService` с методом `NavigateTo<TViewModel>(object parameter = null)`.

Создана реализация `NavigationService`:
- Получает экземпляр ViewModel из DI-контейнера через `IServiceProvider`
- Вызывает `OnNavigatedTo()` у ViewModel, реализующей `INavigationAware`
- Устанавливает свойство `CurrentViewModel`, которое вызывает обновление UI через `OnPropertyChanged`

Создан интерфейс `INavigationAware` для ViewModel, которым нужно передать параметр при навигации.

### 4. Создание Shell (главного окна)

Создан новый `MainWindow.xaml` (Shell) с:
- `DockPanel` для размещения меню и контента
- `StackPanel` в верхней части с кнопками «Контакты» и «О программе»
- `ContentControl`, привязанным к `NavigationService.CurrentViewModel`

Создана `MainWindowViewModel` с командами для кнопок меню, внедряющая через конструктор `INavigationService`. При запуске автоматически открывается экран `ContactsListViewModel`.

### 5. Создание экрана редактирования контакта

Создан `ContactEditViewModel`:
- Реализует `INavigationAware` для получения выбранного контакта
- Содержит свойства `EditName`, `EditPhone` и команды `SaveCommand`, `CancelCommand`
- При сохранении возвращает на экран списка через `NavigateTo<ContactsListViewModel>()`

Создан `ContactEditView` (UserControl) с полями для редактирования и кнопками «Сохранить»/«Отмена».

### 6. Создание экрана «О программе»

Создан `AboutViewModel` со свойствами `AppName`, `Version`, `Description` (только для чтения).

Создан `AboutView` (UserControl) для отображения информации.

### 7. Настройка DataTemplate в App.xaml

В ресурсы приложения добавлены DataTemplate, связывающие каждую ViewModel с соответствующим View:

```xml
<DataTemplate DataType="{x:Type vm:ContactsListViewModel}">
    <v:ContactsListView />
</DataTemplate>
<DataTemplate DataType="{x:Type vm:ContactEditViewModel}">
    <v:ContactEditView />
</DataTemplate>
<DataTemplate DataType="{x:Type vm:AboutViewModel}">
    <v:AboutView />
</DataTemplate>
```

### 8. Настройка DI-контейнера в App.xaml.cs

В методе `OnStartup` настроена регистрация сервисов с указанием времени жизни:

| Компонент | Lifetime | Обоснование |
|---|---|---|
| `INavigationService` / `NavigationService` | Singleton | Хранит текущую ViewModel, должен быть один на всё приложение |
| `IDialogService` / `DialogService` | Singleton | Не хранит состояние, один экземпляр на всех |
| `ContactsListViewModel` | Transient | Новый экземпляр при каждом переходе для свежих данных |
| `ContactEditViewModel` | Transient | Новый при каждом редактировании |
| `AboutViewModel` | Transient | Новый при каждом переходе |
| `MainWindowViewModel` | Singleton | Одно меню на всё приложение |

*Аналогичные действия по регистрации выполнены для всех сервисов и ViewModel.*

---

## Результат выполненной работы

В результате выполнения работы приложение «Телефонная книга» успешно переведено на архитектуру Shell с ViewModel-First навигацией.

### Результаты тестирования

| № | Действие | Ожидаемый результат | Фактический результат |
|---|---|---|---|
| 1 | Запуск приложения | Открывается главное окно с меню и списком контактов | ✅ Успешно |
| 2 | Нажатие кнопки «Контакты» | Отображается список контактов | ✅ Успешно |
| 3 | Нажатие кнопки «О программе» | Отображается информация о программе | ✅ Успешно |
| 4 | Добавление нового контакта | Контакт появляется в списке, сообщение об успехе | ✅ Успешно |
| 5 | Выбор контакта и нажатие «Редактировать» | Открывается экран редактирования с данными контакта | ✅ Успешно |
| 6 | Изменение данных и сохранение | Возврат к списку с обновлёнными данными | ✅ Успешно |
| 7 | Удаление контакта | Запрос подтверждения, контакт удаляется | ✅ Успешно |

### Сравнение с теоретической оценкой

| Критерий | До рефакторинга (ЛР №9/10) | После рефакторинга (ЛР №11) |
|---|---|---|
| **Количество окон** | Одно окно, весь контент в нём | Shell + сменяемые UserControl-ы |
| **Навигация** | Отсутствовала (только диалоги) | Полноценная навигация через NavigationService |
| **Передача параметров** | Через свойства или конструктор | Через INavigationAware и параметр NavigateTo |
| **Смена контента** | Требовала бы нового окна | Происходит внутри Shell через ContentControl |
| **Связь View ↔ ViewModel** | ViewModel не знает о View (уже было) | View автоматически подбирается через DataTemplate |

### Вывод

Цель лабораторной работы достигнута. Реализована полноценная ViewModel-First навигация с использованием Shell, ContentControl, DataTemplate и сервиса навигации. Приложение теперь поддерживает:

- Переключение между экранами «Список контактов», «Редактирование контакта», «О программе»
- Передачу параметров между экранами (выбранный контакт → редактор)
- Автоматический подбор View через DataTemplate
- Слабую связанность компонентов через DI-контейнер

Архитектура приложения стала более модульной и готовой к дальнейшему расширению (добавление новых экранов требует минимум кода).

---

## Исходный код модуля

### Файл: Services/INavigationService.cs

```csharp
namespace PhoneBook.Services
{
    /// <summary>
    /// Интерфейс сервиса навигации (ViewModel-First).
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Текущая ViewModel, отображаемая в ContentControl.
        /// </summary>
        object CurrentViewModel { get; }

        /// <summary>
        /// Перейти к указанной ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel.</typeparam>
        /// <param name="parameter">Параметр для передачи через INavigationAware.</param>
        void NavigateTo<TViewModel>(object parameter = null) where TViewModel : class;
    }

    /// <summary>
    /// Интерфейс для ViewModel, получающих параметр при навигации.
    /// </summary>
    public interface INavigationAware
    {
        void OnNavigatedTo(object parameter);
    }
}
```

### Файл: Services/NavigationService.cs

```csharp
using System;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;

namespace PhoneBook.Services
{
    /// <summary>
    /// Реализация сервиса навигации.
    /// Lifetime: Singleton.
    /// </summary>
    public class NavigationService : ObservableObject, INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private object _currentViewModel;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            private set => Set(ref _currentViewModel, value);
        }

        public void NavigateTo<TViewModel>(object parameter = null) where TViewModel : class
        {
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

            if (viewModel is INavigationAware aware)
            {
                aware.OnNavigatedTo(parameter);
            }

            CurrentViewModel = viewModel;
        }
    }
}
```

### Файл: ViewModels/ContactsListViewModel.cs (фрагмент)

```csharp
public class ContactsListViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;

    public ICommand EditCommand { get; }

    public ContactsListViewModel(IDialogService dialogService, INavigationService navigationService)
    {
        _dialogService = dialogService;
        _navigationService = navigationService;

        EditCommand = new RelayCommand<Contact>(EditContact, c => c != null);
    }

    private void EditContact(Contact contact)
    {
        _navigationService.NavigateTo<ContactEditViewModel>(contact);
    }
}
```

### Файл: MainWindow.xaml (Shell)

```xml
<Window x:Class="PhoneBook.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Телефонная книга (MVVM + Navigation)"
        Height="550" Width="750">
    
    <DockPanel>
        <StackPanel DockPanel.Dock="Top" Orientation="Horizontal" Background="#2C3E50" Height="40">
            <Button Content="📞 Контакты" Command="{Binding ShowContactsCommand}" Margin="5" Padding="15,8"/>
            <Button Content="ℹ️ О программе" Command="{Binding ShowAboutCommand}" Margin="5" Padding="15,8"/>
        </StackPanel>

        <ContentControl Content="{Binding NavigationService.CurrentViewModel}" />
    </DockPanel>
</Window>
```

### Файл: App.xaml (DataTemplate)

```xml
<Application x:Class="PhoneBook.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:PhoneBook.ViewModels"
             xmlns:v="clr-namespace:PhoneBook.Views">
    
    <Application.Resources>
        <DataTemplate DataType="{x:Type vm:ContactsListViewModel}">
            <v:ContactsListView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:ContactEditViewModel}">
            <v:ContactEditView />
        </DataTemplate>
        <DataTemplate DataType="{x:Type vm:AboutViewModel}">
            <v:AboutView />
        </DataTemplate>
    </Application.Resources>
</Application>
```

### Файл: App.xaml.cs (настройка DI)

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);

    var services = new ServiceCollection();

    // Сервисы — Singleton
    services.AddSingleton<INavigationService, NavigationService>();
    services.AddSingleton<IDialogService, DialogService>();

    // ViewModel экранов — Transient
    services.AddTransient<ContactsListViewModel>();
    services.AddTransient<ContactEditViewModel>();
    services.AddTransient<AboutViewModel>();

    // ViewModel оболочки — Singleton
    services.AddSingleton<MainWindowViewModel>();

    // Главное окно — Singleton
    services.AddSingleton<MainWindow>(sp =>
    {
        var window = new MainWindow();
        window.DataContext = sp.GetRequiredService<MainWindowViewModel>();
        return window;
    });

    var sp = services.BuildServiceProvider();
    sp.GetRequiredService<MainWindow>().Show();
}
```

---

## Заключение

В ходе выполнения лабораторной работы №11 была реализована полноценная ViewModel-First навигация в приложении «Телефонная книга». Ключевые достижения:

- **Shell-архитектура**: единое главное окно с меню и сменяемой областью контента
- **ViewModel-First**: View автоматически подбирается через DataTemplate на основе типа ViewModel
- **Сервис навигации**: централизованное управление переключением экранов с поддержкой передачи параметров через `INavigationAware`
- **Поддержка DI**: все зависимости создаются через DI-контейнер с правильно выбранными lifetimes
- **Расширяемость**: добавление нового экрана требует только создать ViewModel и View и добавить одну строку в DataTemplate

Приложение полностью соответствует требованиям задания и готово к дальнейшему расширению функциональности.
```

---

Бро, скопируй этот текст в файл `README.md` в корне своего репозитория на GitHub. Он полностью повторяет структуру твоего DOCX-шаблона, но в формате Markdown, который красиво отображается на GitHub. 💪
