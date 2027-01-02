using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация инструментальной панели инспектора свойств.
    /// По умолчанию прикрепляется к правой стороне рабочей среды и автоматически 
    /// отслеживает изменение выделенных объектов в ILotusWorkbench.
    /// </summary>
    public class LotusPropertyInspectorPaneViewModel : LotusToolPaneBase, ILotusPropertyInspectorPane
    {
        /// <summary>
        /// Фиксированный идентификатор панели инспектора свойств для сохранения раскладки окон.
        /// </summary>
        public const string DefaultContentId = "Lotus.ToolPane.PropertyInspector";

        private readonly ILotusWorkbench? _workbench;
        private ILotusDocument? _trackedDocument;
        private IReadOnlyList<object> _selectedObjects = Array.Empty<object>();
        private string? _searchText;
        private bool _isReadOnly;
        private bool _groupByCategory = true;

        /// <summary>
        /// Инициализирует новый экземпляр панели инспектора свойств.
        /// </summary>
        /// <param name="workbench">Опциональный экземпляр рабочей среды для автоматического отслеживания выделения.</param>
        /// <param name="contentId">Фиксированный идентификатор панели.</param>
        /// <param name="title">Заголовок вкладки.</param>
        /// <param name="preferredWidth">Начальная ширина панели в пикселях.</param>
        public LotusPropertyInspectorPaneViewModel(
            ILotusWorkbench? workbench = null,
            string contentId = DefaultContentId,
            string title = "Свойства",
            double preferredWidth = 320.0)
            : base(
                contentId: contentId,
                title: title,
                preferredSide: LotusDockSide.Right,
                preferredWidth: preferredWidth,
                preferredHeight: 400.0,
                isVisible: true)
        {
            IconKey = "Icon.Properties";
            _workbench = workbench;

            if (_workbench != null)
            {
                _workbench.SelectionChanged += OnWorkbenchSelectionChanged;
                _workbench.ActiveDocumentChanged += OnWorkbenchActiveDocumentChanged;

                BindToDocument(_workbench.ActiveDocument);
                SelectedObjects = _workbench.SelectedObjects;
            }
        }

        /// <inheritdoc />
        public IReadOnlyList<object> SelectedObjects
        {
            get => _selectedObjects;
            set
            {
                var normalized = value ?? Array.Empty<object>();
                if (ReferenceEquals(_selectedObjects, normalized))
                {
                    return;
                }

                _selectedObjects = normalized;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedObject));
                OnSelectedObjectsChanged(_selectedObjects);
            }
        }

        /// <inheritdoc />
        public object? SelectedObject => _selectedObjects.Count > 0 ? _selectedObjects[0] : null;

        /// <inheritdoc />
        public string? SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        /// <inheritdoc />
        public bool IsReadOnly
        {
            get => _isReadOnly;
            set => SetProperty(ref _isReadOnly, value);
        }

        /// <inheritdoc />
        public bool GroupByCategory
        {
            get => _groupByCategory;
            set => SetProperty(ref _groupByCategory, value);
        }

        /// <inheritdoc />
        public void ClearSelection()
        {
            SelectedObjects = Array.Empty<object>();
        }

        /// <summary>
        /// Вызывается при обновлении списка выделенных объектов в инспекторе.
        /// </summary>
        protected virtual void OnSelectedObjectsChanged(IReadOnlyList<object> selectedObjects)
        {
        }

        private void OnWorkbenchSelectionChanged(object? sender, EventArgs e)
        {
            if (_workbench != null)
            {
                SelectedObjects = _workbench.SelectedObjects.ToArray();
            }
        }

        private void OnWorkbenchActiveDocumentChanged(object? sender, ILotusDocument? activeDocument)
        {
            BindToDocument(activeDocument);
        }

        private void BindToDocument(ILotusDocument? document)
        {
            if (_trackedDocument != null)
            {
                _trackedDocument.PropertyChanged -= OnTrackedDocumentPropertyChanged;
            }

            _trackedDocument = document;

            if (_trackedDocument != null)
            {
                _trackedDocument.PropertyChanged += OnTrackedDocumentPropertyChanged;
                IsReadOnly = _trackedDocument.IsReadOnly;
            }
            else
            {
                IsReadOnly = false;
            }
        }

        private void OnTrackedDocumentPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusDocument.IsReadOnly) && _trackedDocument != null)
            {
                IsReadOnly = _trackedDocument.IsReadOnly;
            }
        }

        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_workbench != null)
                {
                    _workbench.SelectionChanged -= OnWorkbenchSelectionChanged;
                    _workbench.ActiveDocumentChanged -= OnWorkbenchActiveDocumentChanged;
                }

                if (_trackedDocument != null)
                {
                    _trackedDocument.PropertyChanged -= OnTrackedDocumentPropertyChanged;
                    _trackedDocument = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}