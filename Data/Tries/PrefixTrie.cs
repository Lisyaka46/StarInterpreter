using StarInterpreter.Commands;
using StarInterpreter.Interfaices;

namespace StarInterpreter.Data.Tries
{
    /// <summary>
    /// Объект префиксного дерева
    /// </summary>
    /// <typeparam name="T">Тип данных хранящийся в нодах дерева</typeparam>
    internal class PrefixTrie<T> where T : IElementPrefixTrie
    {
        /// <summary>
        /// Начальная нода дерева
        /// </summary>
        private readonly PrefixTrieNode<T> RootNode;

        /// <summary>
        /// Инициализировать префиксное дерево
        /// </summary>
        internal PrefixTrie()
        {
            RootNode = new();
        }

        /// <summary>
        /// Добавить элемент в дерево
        /// </summary>
        public void Insert(T Element)
        {
            if (Element.Name.Length == 0)
                throw new ArgumentException("Элемент добавляемый в префиксное дерево не должен содержать пустое имя");
            PrefixTrieNode<T> CurrentNode = RootNode;
            foreach (char Symbol in Element.Name.ToLowerInvariant())
            {
                if (CurrentNode.Childs.TryGetValue(Symbol, out PrefixTrieNode<T>? NextNode))
                {
                    CurrentNode = NextNode;
                    continue;
                }
                else
                {
                    NextNode = new PrefixTrieNode<T>();
                    CurrentNode.Childs.Add(Symbol, NextNode);
                }
                CurrentNode = NextNode;
            }
            if (CurrentNode.Data is not null)
                throw new InvalidOperationException("Невозможно добавить элемент в дерево, так как такой же элемент уже содержится в дереве");
            CurrentNode.Data = Element;
        }

        /// <summary>
        /// Найти все элементы, начинающиеся с указанного префикса
        /// </summary>
        public IEnumerable<T> Search(string Prefix)
        {
            if (Prefix.Length == 0)
                return GetAllElements();
            PrefixTrieNode<T> CurrentNode = RootNode;

            foreach (char Symbol in Prefix.ToLowerInvariant())
            {
                if (CurrentNode.Childs.TryGetValue(Symbol, out PrefixTrieNode<T>? NextNode))
                    CurrentNode = NextNode;
                else
                    return [];
            }

            List<T> Result = [];
            CollectAll(CurrentNode, Result);
            return Result;
        }

        /// <summary>
        /// Удалить элемент из префиксного дерева по его имени
        /// </summary>
        /// <param name="Name">Имя элемента</param>
        public bool Remove(string Name)
        {
            if (Name.Length == 0) return false;
            return Remove(RootNode, Name.ToLowerInvariant(), 0);
        }

        /// <summary>
        /// Произвести удаление от определённой ноды, рекурсивно проводя поиск вглубь
        /// </summary>
        /// <param name="CurrentNode">Начальная нода удаления</param>
        /// <param name="Name">Имя удаляемого элемента</param>
        /// <param name="Index">Индекс выделенного символа имени</param>
        private static bool Remove(PrefixTrieNode<T> CurrentNode, string Name, int Index)
        {
            if (Index == Name.Length)
            {
                if (CurrentNode.Data is null) return false;
                CurrentNode.Data = default;
                return true;
            }

            char Symbol = Name[Index];
            if (!CurrentNode.Childs.TryGetValue(Symbol, out PrefixTrieNode<T>? NextNode)) return false;
            bool IsRemoved = Remove(NextNode, Name, Index + 1);

            if (IsRemoved && NextNode.IsLeaf && NextNode.Data is null)
                CurrentNode.Childs.Remove(Symbol);

            return IsRemoved;
        }

        /// <summary>
        /// Рекурсивный сбор всех элементов из узла и его дочерних узлов
        /// </summary>
        private static void CollectAll(PrefixTrieNode<T> SourceNode, List<T> FromCollect)
        {
            if (SourceNode.Data is not null)
                FromCollect.Add(SourceNode.Data);
            if (SourceNode.IsLeaf) return;

            foreach (var child in SourceNode.Childs.Values)
                CollectAll(child, FromCollect);
        }

        /// <summary>
        /// Получить все элементы дерева
        /// </summary>
        private List<T> GetAllElements()
        {
            List<T> results = [];
            CollectAll(RootNode, results);
            return results;
        }
    }
}
