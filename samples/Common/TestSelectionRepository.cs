using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xarial.XCad;
using Xarial.XCad.Base;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Delegates;
using Xarial.XCad.Documents.Structures;
using Xarial.XCad.Graphics;
using Xarial.XCad.Toolkit.Utils;

namespace Samples.Common
{
    public class TestSelectionRepository : IXSelectionRepository
    {
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public event NewSelectionDelegate NewSelection;

        public event ClearSelectionDelegate ClearSelection;

        public event SubmitSelectionDelegate SubmitSelection;

        public event Action Changed;

        private readonly TestDocument m_Doc;
        private readonly List<IXSelObject> m_Objects;
        private readonly RepositoryHelper<IXSelObject> m_RepoHelper;

        public TestSelectionRepository(TestDocument doc)
        {
            m_Doc = doc;
            m_Objects = new List<IXSelObject>();
            m_RepoHelper = new RepositoryHelper<IXSelObject>(this);
        }

        public int Count => m_Objects.Count;

        public IXSelObject this[string name] => m_RepoHelper.Get(name);

        /// <summary>
        /// Handles the click of the user on the object
        /// </summary>
        public void Pick(TestSelObject obj)
        {
            var args = new SubmitSelectionArguments(obj.RelatedObjects);

            SubmitSelection?.Invoke(m_Doc, obj, args);

            if (!args.Cancel)
            {
                obj.Select(false);
            }
        }

        public void AddRange(IEnumerable<IXSelObject> ents, CancellationToken cancellationToken)
        {
            foreach (var ent in ents.Where(e => !m_Objects.Contains(e)).ToArray())
            {
                m_Objects.Add(ent);
                NewSelection?.Invoke(m_Doc, ent);
            }

            Changed?.Invoke();
        }

        public void RemoveRange(IEnumerable<IXSelObject> ents, CancellationToken cancellationToken)
        {
            foreach (var ent in ents.ToArray())
            {
                m_Objects.Remove(ent);
            }

            Changed?.Invoke();
        }

        public void ReplaceRange(IEnumerable<IXSelObject> ents, CancellationToken cancellationToken)
        {
            Clear();
            AddRange(ents, cancellationToken);
        }

        public void Clear()
        {
            m_Objects.Clear();
            ClearSelection?.Invoke(m_Doc);
            Changed?.Invoke();
        }

        public bool TryGet(string name, out IXSelObject ent) => m_RepoHelper.TryFindByName(name, out ent);

        public IEnumerable Filter(bool reverseOrder, params RepositoryFilterQuery[] filters) => m_RepoHelper.FilterDefault(this, filters, reverseOrder);

        public IEnumerator<IXSelObject> GetEnumerator() => m_Objects.ToList().GetEnumerator();

        public T PreCreate<T>() where T : IXSelObject => throw new NotSupportedException();

        public IXSelCallout PreCreateCallout() => throw new NotSupportedException();
    }
}
