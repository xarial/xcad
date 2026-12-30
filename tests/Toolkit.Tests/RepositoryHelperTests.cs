//*********************************************************************
//xCAD
//Copyright(C) 2026 Xarial Pty Limited
//Product URL: https://www.xcad.net
//License: https://xcad.xarial.com/license/
//*********************************************************************

using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xarial.XCad.Base;
using Xarial.XCad.Exceptions;
using Xarial.XCad.Toolkit.Utils;

namespace Toolkit.Tests
{
    public class RepositoryHelperTests
    {
        public class Entity : IXTransaction
        {
            public bool IsCommitted => false;

            public void Commit(CancellationToken cancellationToken)
            {
            }
        }

        public class FirstEntity : Entity
        {
        }

        public class SecondEntity : Entity
        {
        }

        public class UnknownEntity : Entity
        {
        }

        [Test]
        public void PreCreate_ReturnsNewEntityOfType()
        {
            var helper = CreateHelper();

            var first = helper.PreCreate<FirstEntity>();

            Assert.IsNotNull(first);
            Assert.IsNotNull(helper.PreCreate<SecondEntity>());
            Assert.AreNotSame(first, helper.PreCreate<FirstEntity>());
            Assert.Throws<EntityNotSupportedException>(() => helper.PreCreate<UnknownEntity>());
        }

        [Test]
        public void PreCreate_FromSeveralThreads_ReturnsEntities()
        {
            const int THREADS_COUNT = 4;
            const int HELPERS_COUNT = 5000;

            var helpers = Enumerable.Range(0, HELPERS_COUNT).Select(i => CreateHelper()).ToArray();

            using (var barrier = new Barrier(THREADS_COUNT))
            {
                var tasks = Enumerable.Range(0, THREADS_COUNT).Select(t => Task.Factory.StartNew(() => helpers.Count(h =>
                {
                    barrier.SignalAndWait();

                    try
                    {
                        return h.PreCreate<FirstEntity>() == null || h.PreCreate<SecondEntity>() == null;
                    }
                    catch (Exception)
                    {
                        return true;
                    }
                }), TaskCreationOptions.LongRunning)).ToArray();

                Assert.AreEqual(0, tasks.Sum(t => t.Result));
            }
        }

        private RepositoryHelper<Entity> CreateHelper()
            => new RepositoryHelper<Entity>(new Mock<IXRepository<Entity>>().Object,
                TransactionFactory<Entity>.Create(() => new FirstEntity()),
                TransactionFactory<Entity>.Create(() => new SecondEntity()));
    }
}
