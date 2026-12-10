using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    // This is an either-or class for inputing via the inspector.
    // Its either a reference to a parameter's value in a table
    // Or its a raw value.
    [Serializable]
    public class ParameterValue {
        public ParameterDefinition Parameter;
        public double Value;
        public ParameterMode Mode = ParameterMode.Value;

        public enum ParameterMode {
            Parameter,
            Value,
        }

        public Amount GetValue(ActionContext context) => GetValue(context.Parameters);
        public Amount GetValue(EffectContext context) => GetValue(context.Parameters);
        public Amount GetValue(ParameterTable table) {
            return Mode switch {
                ParameterMode.Parameter => table.GetValue(Parameter),
                ParameterMode.Value => Value,
                _ => throw new ArgumentOutOfRangeException(nameof(Mode), $"Mode {Mode} doesn't exist."),
            };
        }

        public Amount GetPlainValue() {
            if (Mode != ParameterMode.Value) return 0;
            return Value;
        }

        /**
         * Statics
         **/
        public static ParameterValue Raw(double rawValue) => new ParameterValue() 
            { Mode = ParameterMode.Value, Value = rawValue };
        public static ParameterValue From(ParameterDefinition definition) => new ParameterValue()
            { Mode = ParameterMode.Parameter, Parameter = definition };
        
        public static implicit operator ParameterValue(double rawValue) => Raw(rawValue);
        public static implicit operator ParameterValue(ParameterDefinition definition) => From(definition);
    }
}