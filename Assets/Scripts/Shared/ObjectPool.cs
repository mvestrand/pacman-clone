using System.Collections.Generic;

namespace mvlib {
    public class ObjectPool<TObj> where TObj : new() {
        private Stack<TObj> freeObjects = new Stack<TObj>();
        public TObj Create() {
            if (freeObjects.Count == 0)
                return new TObj();
            else
                return freeObjects.Pop();
        }
        public void Release(TObj obj) {
            freeObjects.Push(obj);
        }
    }

}
