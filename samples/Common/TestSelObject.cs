using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Xarial.XCad;
using Xarial.XCad.Data;
using Xarial.XCad.Documents;

namespace Samples.Common
{
    public abstract class TestSelObject : IXSelObject, IHasName
    {
        IXDocument IXObject.OwnerDocument => Document;

        public IXApplication OwnerApplication => Document.OwnerApplication;

        public TestDocument Document { get; }

        public string Name { get; set; }

        public virtual IReadOnlyList<IXSelObject> RelatedObjects => Array.Empty<IXSelObject>();

        public bool IsSelected => Document.Selections.Contains(this);

        public bool IsAlive => true;

        public bool IsCommitted => true;

        public ITagsManager Tags => throw new NotSupportedException();

        protected TestSelObject(TestDocument doc, string name)
        {
            Document = doc;
            Name = name;
        }

        public void Select(bool append)
        {
            var objects = new IXSelObject[] { this };

            if (append)
            {
                Document.Selections.AddRange(objects, CancellationToken.None);
            }
            else
            {
                Document.Selections.ReplaceRange(objects, CancellationToken.None);
            }
        }

        public bool Equals(IXObject other) => ReferenceEquals(this, other);

        public void Commit(CancellationToken cancellationToken)
        {
        }

        public void Delete() => throw new NotSupportedException();

        public void Serialize(Stream stream) => throw new NotSupportedException();
    }
}
