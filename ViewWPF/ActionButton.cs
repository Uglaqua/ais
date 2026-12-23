using System;
using System.Windows;
using System.Windows.Controls;

namespace ViewWPF
{
    // Обычная кнопка WPF, к которой можно привязать действие из ViewModel.
    public class ActionButton : Button
    {
        public static readonly DependencyProperty ClickActionProperty =
            DependencyProperty.Register(nameof(ClickAction), typeof(Action), typeof(ActionButton));

        public Action ClickAction
        {
            get => (Action)GetValue(ClickActionProperty);
            set => SetValue(ClickActionProperty, value);
        }

        protected override void OnClick()
        {
            base.OnClick();
            ClickAction?.Invoke();
        }
    }
}
