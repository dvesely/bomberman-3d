using System;
using System.Collections;
using System.Collections.Generic;

namespace CustomInventory
{
    public class Inventory : Inventory<InventoryItem>
    {
        public InventoryItem this[string bombName]
        {
            get
            {
                var item = FindByBombName(bombName);
                return item == null ? null : item.Data;
            }
        }        

        public void RemoveCount(string bombName)
        {
            var item = FindByBombName(bombName);

            RemoveCount(item, 1);
        }

        public void RemoveAllExpectFirst()
        {            
            if (items.Count > 1)
            {
                items.RemoveRange(1, items.Count - 1);
                currentIndex = 0;
                onChangeCurrent();
            }
        }

        public void ChangeTo(InventoryItem item)
        {
            var index = items.FindIndex(x => x.Data.Equals(item));
            ChangeIndex(index);
        }

        private Item FindByBombName(string bombName)
        {
            var result = items.Find(x => x.Data.BombName.Equals(bombName));

            //if (result == null) throw new ArgumentException(String.Format("{1}[string bombName]: Bomba '{0}' v inventari neexistuje.", bombName, typeof(Inventory)));

            return result;
        }
    }

    public class Inventory<T>
    {
        public class Item
        {
            public int Count
            {
                get { return count; }

                internal set
                {
                    if (value < 0)
                        throw new ArgumentException("Count can't be negative.");

                    count = value;
                }
            }
            public T Data { get; private set; }

            private int count;

            public Item(T data, int count)
            {
                Count = count;
                Data = data;
            }

            public override bool Equals(object obj)
            {
                Item item = obj as Item;

                if (item == null)
                    return false;

                return Data.Equals(item.Data) && Count.Equals(item.Count);
            }

            public override string ToString()
            {
                return "Item[Data=" + Data + ", Count=" + Count + "]";
            }
        }

        public const int COUNT_INFINITE = 0;

        public int Count { get { return items.Count; } }
        public bool IsEmpty { get { return Count == 0; } }
        public Item Current { get { return currentIndex < 0 ? null : items[currentIndex]; } }

        public delegate void ChangeCurrentEventHandler(object sender, EventArgs evt);
        public delegate void ChangeCurrentCountEventHandler(Item item);

        public event ChangeCurrentEventHandler ChangeCurrent = delegate { };
        public event ChangeCurrentCountEventHandler ChangeCurrentCount = delegate { };
        public event Action<T> OnRemoveItem = delegate { };
        public event Action<T> OnAddNewItem = delegate { };

        protected List<Item> items;
        protected int currentIndex;

        public Inventory()
        {
            items = new List<Item>();
            currentIndex = -1;
        }

        public void Add(T item)
        {
            Add(item, COUNT_INFINITE);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item">Item in inventory</param>
        /// <param name="count">Count of item in inventory(zero means infinite)</param>
        public void Add(T item, int count)
        {
            Item founded = items.Find(i => i.Data.Equals(item));

            if (founded != null)
            {
                if (founded.Count == COUNT_INFINITE)
                    return;

                if (count == COUNT_INFINITE)
                    founded.Count = COUNT_INFINITE;
                else
                    founded.Count += count;
                
                if (founded == Current)
                    onChangeCurrentCount(founded);
            }
            else
            {
                items.Add(new Item(item, count));
                OnAddNewItem(item);
            }

            if (Count == 1)
            {
                currentIndex = 0;
                onChangeCurrent();
            }
        }

        public void ToNext()
        {
            if (IsEmpty)
                throw new EmptyException("Inventory is empty.");

            currentIndex = ++currentIndex % Count;
            onChangeCurrent();
        }

        public void ToPrev()
        {
            if (IsEmpty)
                throw new EmptyException("Inventory is empty.");

            toPrev();
            onChangeCurrent();
        }

        public virtual void Clear()
        {
            items.Clear();
            currentIndex = -1;

            onChangeCurrent();
        }

        public void RemoveCount()
        {
            RemoveCount(1);
        }

        /// <summary>
        /// Remove amount of count from current item
        /// </summary>
        public void RemoveCount(int amount)
        {
            Item current = items[currentIndex];

            RemoveCount(current, amount);
        }

        public void RemoveCount(Item item, int amount)
        {
            if (IsEmpty)
                throw new EmptyException("Inventory is empty.");

            if (item == null)
                throw new ArgumentNullException("Z inventare nelze odstranit NULL hodnotu.");

            if (item.Count == COUNT_INFINITE)
                return;

            item.Count -= amount;

            if (item.Count == 0)
            {
                var current = items[currentIndex];

                if (!items.Remove(item))
                    throw new ArgumentNullException("Item nebyl nalezen.");

                if (item == current)
                {
                    if (currentIndex == Count)
                    {
                        currentIndex--;
                    }
                    onChangeCurrent();
                }

                OnRemoveItem(item.Data);
            }
            else if (item == items[currentIndex])
            {
                onChangeCurrentCount(items[currentIndex]);
            }
        }

        private void toPrev()
        {
            if (currentIndex == 0)
                currentIndex = Count - 1;
            else
                currentIndex--;
        }

        protected void ChangeIndex(int index)
        {
            if (0 > index || index >= items.Count)
                throw new ArgumentOutOfRangeException("Index je mimo rozsah inventare.");

            currentIndex = index;
            onChangeCurrent();
        }

        protected void onChangeCurrent()
        {
            ChangeCurrent(this, EventArgs.Empty);
        }

        protected void onChangeCurrentCount(Item item)
        {
            ChangeCurrentCount(item);
        }

        public IEnumerable<Item> GetEnumerator()
        {
            return items;
        }
    }
}