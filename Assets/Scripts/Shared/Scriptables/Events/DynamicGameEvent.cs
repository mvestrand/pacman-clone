using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;
using System.Linq;

using mvlib;

[CreateAssetMenu(menuName ="Scriptables/Event/Dynamic Event", order=0)]
public class DynamicGameEvent : ScriptableObject {

    [SerializeField] private SerializableType[] argTypes;
    private List<DynamicGameEventCallbackBase> callbacks;

    public DynamicGameEvent() {
        callbacks = new List<DynamicGameEventCallbackBase>();
    }

    void Awake() {
        if (callbacks == null)
            callbacks = new List<DynamicGameEventCallbackBase>();
    }

    public void Deregister(Action action) { Deregister((Delegate)action); }
    public void Deregister<T1>(Action<T1> action) { Deregister((Delegate)action); }
    public void Deregister<T1,T2>(Action<T1,T2> action) { Deregister((Delegate)action); }
    public void Deregister<T1,T2,T3>(Action<T1,T2,T3> action) { Deregister((Delegate)action); }
    public void Deregister<T1,T2,T3,T4>(Action<T1,T2,T3,T4> action) { Deregister((Delegate)action); }
    public void Deregister<T1,T2,T3,T4,T5>(Action<T1,T2,T3,T4,T5> action) { Deregister((Delegate)action); }
    private void Deregister(Delegate action) {
        for (int i = callbacks.Count - 1; i >= 0; i--) {
            if (callbacks[i].IsEqual(action)) {
                callbacks.RemoveAt(i);
                return; // Assumes the action was only added once
            }
        } // action wasn't found. Report as an error
        Debug.LogErrorFormat("Cannot deregister delegate ({0}) from event ({1}): delegate was not found", action?.ToString(), this.name);
    }
    public void Register(Action action) {
        // Don't typecheck, calls without parameters are always allowed
        callbacks.Add(DynamicGameEventCallback.Create(action));
    }
    public void Register<T1>(Action<T1> action) {
        if (argTypes != null && argTypes.Length == 1
            && ValidateArgument<T1>(argTypes[0].Value))
        {
            callbacks.Add(DynamicGameEventCallback<T1>.Create(action));
        }
        else
            Debug.LogErrorFormat("Failed to register listener ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+typeof(T1).FullName+">");
    }

    public void Register<T1,T2>(Action<T1,T2> action) {
        if (argTypes != null && argTypes.Length == 2
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value) )
        {
            callbacks.Add(DynamicGameEventCallback<T1,T2>.Create(action));
        }
        else
            Debug.LogErrorFormat("Failed to register listener ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName)+">");
    }

    public void Register<T1,T2,T3>(Action<T1,T2,T3> action) {
        if (argTypes != null && argTypes.Length == 3
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value)
            && ValidateArgument<T3>(argTypes[2].Value) )
        {
            callbacks.Add(DynamicGameEventCallback<T1,T2,T3>.Create(action));
        }
        else
            Debug.LogErrorFormat("Failed to register listener ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName, typeof(T3).FullName)+">");
    }

    public void Register<T1,T2,T3,T4>(Action<T1,T2,T3,T4> action) {
        if (argTypes != null && argTypes.Length == 4
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value)
            && ValidateArgument<T3>(argTypes[2].Value) && ValidateArgument<T4>(argTypes[3].Value) )
        {
            callbacks.Add(DynamicGameEventCallback<T1,T2,T3,T4>.Create(action));
        }
        else
            Debug.LogErrorFormat("Failed to register listener ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName, typeof(T3).FullName, typeof(T4).FullName)+">");
    }

    public void Register<T1,T2,T3,T4,T5>(Action<T1,T2,T3,T4,T5> action) {
        if (argTypes != null && argTypes.Length == 5
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value)
            && ValidateArgument<T3>(argTypes[2].Value) && ValidateArgument<T4>(argTypes[3].Value)
            && ValidateArgument<T5>(argTypes[4].Value) )
        {
            callbacks.Add(DynamicGameEventCallback<T1,T2,T3,T4,T5>.Create(action));
        }
        else
            Debug.LogErrorFormat("Failed to register listener ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName, typeof(T3).FullName, typeof(T4).FullName,
                typeof(T5).FullName)+">");
    }



    public void Raise() {
        if (argTypes == null || argTypes.Length == 0)
            for (int i = callbacks.Count-1; i >= 0; i--) {
                callbacks[i].Raise(this);
            }
        else
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<void>");
    }

    public void Raise<T1>(T1 arg1) {
        if (argTypes != null && argTypes.Length == 1
            && ValidateArgument<T1>(argTypes[0].Value))
        {
            for (int i = callbacks.Count-1; i >= 0; i--) {
                callbacks[i].Raise(this, arg1);
            }
        }
        else
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+typeof(T1).FullName+">");
    }

        public void Raise<T1,T2>(T1 arg1, T2 arg2) {
        if (argTypes != null && argTypes.Length == 2
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value) )
        {
            for (int i = callbacks.Count-1; i >= 0; i--) {
                callbacks[i].Raise(this, arg1, arg2);
            }
        }
        else
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName)+">");
    }

    public void Raise<T1,T2,T3>(T1 arg1, T2 arg2, T3 arg3) {
        if (argTypes != null && argTypes.Length == 3
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value)
            && ValidateArgument<T3>(argTypes[2].Value) )
        {
            for (int i = callbacks.Count-1; i >= 0; i--) {
                callbacks[i].Raise(this, arg1, arg2, arg3);
            }
        }
        else
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName, typeof(T3).FullName)+">");
    }

    public void Raise<T1,T2,T3,T4>(T1 arg1, T2 arg2, T3 arg3, T4 arg4) {
        if (argTypes != null && argTypes.Length == 4
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value)
            && ValidateArgument<T3>(argTypes[2].Value) && ValidateArgument<T4>(argTypes[3].Value) )
        {
            for (int i = callbacks.Count-1; i >= 0; i--) {
                callbacks[i].Raise(this, arg1, arg2, arg3, arg4);
            }
        }
        else
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName, typeof(T3).FullName, typeof(T4).FullName)+">");
    }

    public void Raise<T1,T2,T3,T4,T5>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) {
        if (argTypes != null && argTypes.Length == 5
            && ValidateArgument<T1>(argTypes[0].Value) && ValidateArgument<T2>(argTypes[1].Value)
            && ValidateArgument<T3>(argTypes[2].Value) && ValidateArgument<T4>(argTypes[3].Value)
            && ValidateArgument<T5>(argTypes[4].Value) )
        {
            for (int i = callbacks.Count-1; i >= 0; i--) {
                callbacks[i].Raise(this, arg1, arg2, arg3, arg4, arg5);
            }
        }
        else
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                this.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",typeof(T1).FullName, typeof(T2).FullName, typeof(T3).FullName, typeof(T4).FullName,
                typeof(T5).FullName)+">");
    }


    private static bool ValidateArgument<TGiven>(Type expected) {
        return expected?.IsAssignableFrom(typeof(TGiven)) == true;
    }


    public IEnumerable<Type> GetExpectedArguments() { 
        return (argTypes != null ? argTypes.Select(x => x.Value) : Enumerable.Empty<Type>()); 
    }
    public string GetExpectedArgumentsString() {
        if (argTypes == null || argTypes.Length == 0)
            return "<void>";
        return "<"+String.Join(",", argTypes.Select(x => x.Value?.FullName))+">";
    }



    // =================================================================================
    // Base Game Event Callback
    // Provides base Raise() implementations that log an error when called
    // =================================================================================
    private abstract class DynamicGameEventCallbackBase {
        protected Delegate del;
        public abstract IEnumerable<Type> GetExpectedArguments();
        public abstract string GetExpectedArgumentsString();
        public abstract void Release();
        public virtual void Raise(DynamicGameEvent gameEvent) {     
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                gameEvent.name, GetExpectedArgumentsString(), 
                "<void>");
        }
        public virtual void Raise(DynamicGameEvent gameEvent, object arg1) { 
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                gameEvent.name, GetExpectedArgumentsString(), 
                "<"+arg1?.GetType().FullName+">");
        }
        public virtual void Raise(DynamicGameEvent gameEvent, object arg1, object arg2) { 
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                gameEvent.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",arg1?.GetType().FullName, arg2?.GetType().FullName)+">");
        }
        public virtual void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3) { 
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                gameEvent.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",arg1?.GetType().FullName, arg2?.GetType().FullName, arg3?.GetType().FullName)+">");
        }
        public virtual void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3, object arg4) { 
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                gameEvent.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",arg1?.GetType().FullName, arg2?.GetType().FullName, arg3?.GetType().FullName, arg4?.GetType().FullName)+">");
        }

        public virtual void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3, object arg4, object arg5) { 
            Debug.LogErrorFormat("Failed to raise event ({0}): Mismatched arguments: expected {1} | received {2}", 
                gameEvent.name, GetExpectedArgumentsString(), 
                "<"+String.Join(",",arg1?.GetType().FullName, arg2?.GetType().FullName, arg3?.GetType().FullName, arg4?.GetType().FullName,
                                    arg5?.GetType().FullName)+">");
        }

        public bool IsEqual(Delegate otherDelegate) {
            return this.del == otherDelegate;
        }
    }

    // ==================================================
    // Zero Argument Callback
    // ==================================================

    private class DynamicGameEventCallback : DynamicGameEventCallbackBase {
        private static ObjectPool<DynamicGameEventCallback> objectPool = new ObjectPool<DynamicGameEventCallback>();
        private Action action;

        public override IEnumerable<Type> GetExpectedArguments() { return Enumerable.Empty<Type>(); }
        public override string GetExpectedArgumentsString() { return "<void>"; }
        public static DynamicGameEventCallback Create(Action action) {
            var newObject = objectPool.Create();
            newObject.del = action;
            newObject.action = action;
            return newObject;
        }
        public override void Release() { action = null; objectPool.Release(this); }
        public override void Raise(DynamicGameEvent gameEvent) { action(); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1) { action(); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2) { action(); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3) { action(); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3, object arg4) { action(); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3, object arg4, object arg5) { action(); }
    }

    // ==================================================
    // One Argument Callback
    // ==================================================
    private class DynamicGameEventCallback<P1> : DynamicGameEventCallbackBase {
        private static ObjectPool<DynamicGameEventCallback<P1>> objectPool = new ObjectPool<DynamicGameEventCallback<P1>>();
        private Action<P1> action;

        public override IEnumerable<Type> GetExpectedArguments() { return new Type[]{typeof(P1)}; }
        public override string GetExpectedArgumentsString() { return "<"+typeof(P1).FullName+">"; }
        public static DynamicGameEventCallback<P1> Create(Action<P1> action) {
            var newObject = objectPool.Create();
            newObject.del = action;
            newObject.action = action;
            return newObject;
        }
        public override void Release() { action = null; objectPool.Release(this); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1) { action((P1)arg1); }
    }

    // ==================================================
    // Two Argument Callback
    // ==================================================

    private class DynamicGameEventCallback<P1,P2> : DynamicGameEventCallbackBase {
        private static ObjectPool<DynamicGameEventCallback<P1,P2>> objectPool = new ObjectPool<DynamicGameEventCallback<P1,P2>>();
        private Action<P1,P2> action;

        public override IEnumerable<Type> GetExpectedArguments() { return new Type[]{typeof(P1), typeof(P2)}; }
        public override string GetExpectedArgumentsString() { return "<"+String.Join(",",typeof(P1).FullName,typeof(P2).FullName)+">"; }
        public static DynamicGameEventCallback<P1,P2> Create(Action<P1,P2> action) {
            var newObject = objectPool.Create();
            newObject.del = action;
            newObject.action = action;
            return newObject;
        }
        public override void Release() { action = null; objectPool.Release(this); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2) { action((P1)arg1,(P2)arg2); }
    }

    // ==================================================
    // Three Argument Callback
    // ==================================================

    private class DynamicGameEventCallback<P1,P2,P3> : DynamicGameEventCallbackBase {
        private static ObjectPool<DynamicGameEventCallback<P1,P2,P3>> objectPool = new ObjectPool<DynamicGameEventCallback<P1,P2,P3>>();
        private Action<P1,P2,P3> action;

        public override IEnumerable<Type> GetExpectedArguments() { return new Type[]{typeof(P1), typeof(P2), typeof(P3)}; }
        public override string GetExpectedArgumentsString() { return "<"+String.Join(",",typeof(P1).FullName,typeof(P2).FullName,typeof(P3).FullName)+">"; }
        public static DynamicGameEventCallback<P1,P2,P3> Create(Action<P1,P2,P3> action) {
            var newObject = objectPool.Create();
            newObject.del = action;
            newObject.action = action;
            return newObject;
        }
        public override void Release() { action = null; objectPool.Release(this); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3) { action((P1)arg1,(P2)arg2,(P3)arg3); }
    }

    // ==================================================
    // Four Argument Callback
    // ==================================================

    private class DynamicGameEventCallback<P1,P2,P3,P4> : DynamicGameEventCallbackBase {
        private static ObjectPool<DynamicGameEventCallback<P1,P2,P3,P4>> objectPool = new ObjectPool<DynamicGameEventCallback<P1,P2,P3,P4>>();
        private Action<P1,P2,P3,P4> action;

        public override IEnumerable<Type> GetExpectedArguments() { return new Type[]{typeof(P1), typeof(P2), typeof(P3), typeof(P4)}; }
        public override string GetExpectedArgumentsString() { return "<"+String.Join(",",typeof(P1).FullName,typeof(P2).FullName,typeof(P3).FullName,typeof(P4).FullName)+">"; }
        public static DynamicGameEventCallback<P1,P2,P3,P4> Create(Action<P1,P2,P3,P4> action) {
            var newObject = objectPool.Create();
            newObject.del = action;
            newObject.action = action;
            return newObject;
        }
        public override void Release() { action = null; objectPool.Release(this); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3, object arg4) { action((P1)arg1,(P2)arg2,(P3)arg3,(P4)arg4); }
    }

    // ==================================================
    // Five Argument Callback
    // ==================================================

    private class DynamicGameEventCallback<P1,P2,P3,P4,P5> : DynamicGameEventCallbackBase {
        private static ObjectPool<DynamicGameEventCallback<P1,P2,P3,P4,P5>> objectPool = new ObjectPool<DynamicGameEventCallback<P1,P2,P3,P4,P5>>();
        private Action<P1,P2,P3,P4,P5> action;

        public override IEnumerable<Type> GetExpectedArguments() { return new Type[]{typeof(P1), typeof(P2), typeof(P3), typeof(P4), typeof(P5)}; }
        public override string GetExpectedArgumentsString() { return "<"+String.Join(",",typeof(P1).FullName,typeof(P2).FullName,typeof(P3).FullName,typeof(P4).FullName,typeof(P5).FullName)+">"; }
        public static DynamicGameEventCallback<P1,P2,P3,P4,P5> Create(Action<P1,P2,P3,P4,P5> action) {
            var newObject = objectPool.Create();
            newObject.del = action;
            newObject.action = action;
            return newObject;
        }
        public override void Release() { action = null; objectPool.Release(this); }
        public override void Raise(DynamicGameEvent gameEvent, object arg1, object arg2, object arg3, object arg4, object arg5) { action((P1)arg1,(P2)arg2,(P3)arg3,(P4)arg4,(P5)arg5); }
    }
}

