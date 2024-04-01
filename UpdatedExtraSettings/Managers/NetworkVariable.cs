using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UpdatedExtraSettings.Managers
{
    [Serializable]
    public class NetworkVariable<T>
    {
        public int syncID;
        public Action<T>? OnValueChanged;

        private protected T internalValue;

        public virtual T Value 
        {
            get
            {
                return internalValue;
            }
            set 
            {
                if (!internalValue.Equals(value))
                    Set(value);
            }
        }

        private void Set(T value) 
        { 
            T oldValue = internalValue;
            internalValue = value;
            OnValueChanged?.Invoke(value);
        }

        public void SyncVariable(T value) => Set(value);

        public NetworkVariable(T value = default(T)) 
        {
            internalValue = value;
            syncID = NetworkTransmission.NetworkBools.Count;
            if (typeof(T) == typeof(bool))
                NetworkTransmission.NetworkBools.Add(syncID, this as NetworkVariable<bool>);
        }
    }
}
