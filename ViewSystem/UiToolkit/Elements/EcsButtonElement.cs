namespace UniGame.LeoEcs.ViewSystem.UiToolkit.Elements
{
    using System;
    using UnityEngine.UIElements;

    [UxmlElement]
    public partial class EcsButtonElement : EcsUiToolkitElement<EcsButtonElement>
    {
        public const string ButtonClassName = "ecs-button__control";
        
        private readonly Button _button;
        private bool _clicked;
        
        [UxmlAttribute]
        public string Text
        {
            get => _button.text;
            set => _button.text = value;
        }
        
        public override VisualElement contentContainer => _button;

        public bool IsHovered { get; private set; }

        public EcsButtonElement()
        {
            _button = new Button(OnClick);
            _button.AddToClassList(ButtonClassName);

            hierarchy.Add(_button);

            RegisterCallback<PointerEnterEvent>(_ => IsHovered = true);
            RegisterCallback<PointerLeaveEvent>(_ => IsHovered = false);
        }

        public bool TakeClick()
        {
            if (!_clicked)
                return false;

            _clicked = false;
            return true;
        }

        /// <summary>
        /// Включает и выключает кнопку. Выключенная серая и кликов не принимает.
        /// Без смены значения ничего не делает, поэтому звать можно каждый кадр.
        /// </summary>
        public void SetInteractable(bool value)
        {
            if (_button.enabledSelf == value)
                return;

            _button.SetEnabled(value);

            if (!value)
                _clicked = false;
        }

        private void OnClick()
        {
            _clicked = true;
        }
    }
}