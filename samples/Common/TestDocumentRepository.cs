using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Xarial.XCad.Base;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Delegates;
using Xarial.XCad.Documents.Services;
using Xarial.XCad.Toolkit.Utils;

namespace Samples.Common
{
    public class TestDocumentRepository : IXDocumentRepository
    {
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        IXDocument IXDocumentRepository.Active { get => Active; set => throw new NotSupportedException(); }

        public event DocumentEventDelegate DocumentActivated { add { } remove { } }
        public event DocumentEventDelegate DocumentLoaded { add { } remove { } }
        public event DocumentEventDelegate DocumentOpened { add { } remove { } }
        public event DocumentEventDelegate NewDocumentCreated { add { } remove { } }

        public TestDocument Active { get; }

        private readonly RepositoryHelper<IXDocument> m_RepoHelper;

        public TestDocumentRepository(TestDocument doc)
        {
            Active = doc;
            m_RepoHelper = new RepositoryHelper<IXDocument>(this);
        }

        public int Count => 1;

        public IXDocument this[string name] => m_RepoHelper.Get(name);

        public bool TryGet(string name, out IXDocument ent) => m_RepoHelper.TryFindByName(name, out ent);

        public IEnumerable Filter(bool reverseOrder, params RepositoryFilterQuery[] filters) => m_RepoHelper.FilterDefault(this, filters, reverseOrder);

        public IEnumerator<IXDocument> GetEnumerator()
        {
            yield return Active;
        }

        public void AddRange(IEnumerable<IXDocument> ents, CancellationToken cancellationToken) => throw new NotSupportedException();

        public void RemoveRange(IEnumerable<IXDocument> ents, CancellationToken cancellationToken) => throw new NotSupportedException();

        public T PreCreate<T>() where T : IXDocument => throw new NotSupportedException();

        public void RegisterHandler<THandler>(Func<THandler> handlerFact) where THandler : IDocumentHandler => throw new NotSupportedException();

        public void UnregisterHandler<THandler>() where THandler : IDocumentHandler => throw new NotSupportedException();

        public THandler GetHandler<THandler>(IXDocument doc) where THandler : IDocumentHandler => throw new NotSupportedException();
    }
}
