using System;

namespace ChronoDigger.Utils {
    // For Serializing IdObjectReferences
    public abstract class IdObjectReference {
        public string Id;

        public IdScriptableObject GetIdScriptableObject() {
            if (string.IsNullOrEmpty(Id)) return null;
            return IdScriptableObject.GetFromRegistry(Id);
        }
    }

    [Serializable]
    public class IdObjectReference<T> : IdObjectReference where T : IdScriptableObject  {
        public T Reference => GetReference();
        private T _cachedReference;

        public IdObjectReference(T idObject) {
            Id = idObject.Id;
            _cachedReference = idObject;
        }

        private T FindReference() {
            var idObj = GetIdScriptableObject();
            return idObj != null ? (T)idObj : null;
        }

        public T GetReference() {
            if (_cachedReference != null) return _cachedReference;
            _cachedReference = FindReference();
            return _cachedReference;
        }
    }
}