// Signatures of the game types the mod uses, so it can be built without the game installed.
using System;
using Godot;

namespace GamesByMalcs.Melvor2
{
    public class Game
    {
        public EventLog.EventLogManager EventLog => throw null!;
        public bool IsSaveLoaded => throw null!;
    }
}

namespace GamesByMalcs.Melvor2.Core
{
    public class ValueChangedEventArgs<T> : EventArgs
    {
        public ValueChangedEventArgs(T oldValue, T newValue) => throw null!;
    }

    public class ItemRemovedEventArgs<T> : EventArgs
    {
        public ItemRemovedEventArgs(int index, T item) => throw null!;
    }
}

namespace GamesByMalcs.Melvor2.EventLog
{
    public interface IEventLogEntry
    {
        event EventHandler<Core.ValueChangedEventArgs<bool>>? IsReadChanged;
        string GetDescription();
    }

    public class ActionStoppedWithReasonEventLogEntry
    {
    }

    public class EventLogManager
    {
    }

    public class EventLogView : Control
    {
    }
}

namespace GamesByMalcs.Melvor2.Entities.Hunting
{
    public class HuntingActionComponent
    {
    }
}

namespace GamesByMalcs.Melvor2.Localization
{
    public class LocalizedString
    {
        public LocalizedString(string message) => throw null!;
        public string Text => throw null!;
    }
}
