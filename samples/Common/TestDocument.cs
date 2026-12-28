using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Xarial.XCad;
using Xarial.XCad.Annotations;
using Xarial.XCad.Base;
using Xarial.XCad.Data;
using Xarial.XCad.Documents;
using Xarial.XCad.Documents.Delegates;
using Xarial.XCad.Documents.Enums;
using Xarial.XCad.Documents.Services;
using Xarial.XCad.Features;

namespace Samples.Common
{
    public class TestDocument : IXDocument
    {
        IXSelectionRepository IXDocument.Selections => Selections;

        public event DataStoreAvailableDelegate StreamReadAvailable { add { } remove { } }
        public event DataStoreAvailableDelegate StorageReadAvailable { add { } remove { } }
        public event DataStoreAvailableDelegate StreamWriteAvailable { add { } remove { } }
        public event DataStoreAvailableDelegate StorageWriteAvailable { add { } remove { } }
        public event DocumentEventDelegate Rebuilt;
        public event DocumentSaveDelegate Saving { add { } remove { } }
        public event DocumentSavedDelegate Saved { add { } remove { } }
        public event DocumentCloseDelegate Closing { add { } remove { } }
        public event DocumentEventDelegate Destroyed;

        public IReadOnlyList<TestBody> Bodies { get; }

        /// <summary>
        /// All bodies and faces of this document
        /// </summary>
        public IReadOnlyList<TestSelObject> Objects => Bodies.SelectMany(b => new TestSelObject[] { b }.Concat(b.Faces.Cast<TestFace>())).ToArray();

        public TestSelectionRepository Selections { get; }

        public IXApplication OwnerApplication { get; }

        public IXDocument OwnerDocument => this;

        public string Name { get => System.IO.Path.GetFileNameWithoutExtension(Path); set => throw new NotSupportedException(); }

        public string Path { get; set; }

        public string Template { get; set; }

        public bool IsDirty { get; set; }

        public DocumentState_e State { get; set; }

        public bool IsAlive => true;

        public bool IsCommitted => true;

        public int UpdateStamp => 0;

        public ITagsManager Tags => throw new NotSupportedException();

        public IXIdentifier Id => throw new NotSupportedException();

        public IXVersion Version => throw new NotSupportedException();

        public IXUnits Units => throw new NotSupportedException();

        public IXDocumentOptions Options => throw new NotSupportedException();

        public IXModelViewRepository ModelViews => throw new NotSupportedException();

        public IXDocumentGraphics Graphics => throw new NotSupportedException();

        public IXAnnotationRepository Annotations => throw new NotSupportedException();

        public IXFeatureRepository Features => throw new NotSupportedException();

        public IXDocumentDependencies Dependencies => throw new NotSupportedException();

        public IXDimensionRepository Dimensions => throw new NotSupportedException();

        public IXPropertyRepository Properties => throw new NotSupportedException();

        public TestDocument(IXApplication app, string path)
        {
            OwnerApplication = app;
            Path = path;
            Selections = new TestSelectionRepository(this);

            Bodies = new TestBody[]
            {
                new TestBody(this, "Body1", 0.02, 0.0005),
                new TestBody(this, "Body2", 0.01, 0.03)
            };
        }

        public bool Equals(IXObject other) => ReferenceEquals(this, other);

        public void Commit(CancellationToken cancellationToken)
        {
        }

        public void Rebuild() => Rebuilt?.Invoke(this);

        public void Close() => Destroyed?.Invoke(this);

        public void Dispose()
        {
        }

        public void Save() => throw new NotSupportedException();

        public void Serialize(Stream stream) => throw new NotSupportedException();

        public IXSaveOperation PreCreateSaveAsOperation(string filePath) => throw new NotSupportedException();

        public Stream OpenStream(string name, bool write) => throw new NotSupportedException();

        public IStorage OpenStorage(string name, bool write) => throw new NotSupportedException();

        public TObj DeserializeObject<TObj>(Stream stream) where TObj : IXObject => throw new NotSupportedException();

        public IOperationGroup PreCreateOperationGroup() => throw new NotSupportedException();
    }
}
