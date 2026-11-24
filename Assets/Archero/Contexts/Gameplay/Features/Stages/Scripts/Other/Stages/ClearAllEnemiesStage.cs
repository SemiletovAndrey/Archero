using System;
using System.Collections.Generic;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.AI.Enemy;
using Gameplay.Features.LifeCycle;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Stages
{
    public class ClearAllEnemiesStage : IStage
    {
        private ClearAllEnemiesStageConfig _clearAllEnemiesStageConfig;
        private IEnemyFactory _enemyFactory;

        private ReactiveEvent _completed = new ReactiveEvent();
        private bool _inProcess;
        
        private Dictionary<Entity, IDisposable> _spawnedEntitiesToRemoveReason = new Dictionary<Entity, IDisposable>();

        public ClearAllEnemiesStage(ClearAllEnemiesStageConfig clearAllEnemiesStageConfig, IEnemyFactory enemyFactory)
        {
            _clearAllEnemiesStageConfig = clearAllEnemiesStageConfig;
            _enemyFactory = enemyFactory;
        }

        public IReadOnlyEvent CompletedEvent =>  _completed;

        public void Dispose()
        {
            foreach (KeyValuePair<Entity, IDisposable> item in _spawnedEntitiesToRemoveReason)
            {
                item.Value.Dispose();
            }
            
            _spawnedEntitiesToRemoveReason.Clear();
            
            _inProcess = false;
        }

        public void Start()
        {
            if (_inProcess)
                throw new System.InvalidOperationException("Already started");

            SpawnEnemies();
            
            _inProcess = true;
        }

        public void Update(float deltaTime)
        {
            if (!_inProcess)
                return;

            if (_spawnedEntitiesToRemoveReason.Count == 0)
            {
                ProcessEnd();
            }
        }

        public void Cleanup()
        {
            foreach (KeyValuePair<Entity, IDisposable> item in _spawnedEntitiesToRemoveReason)
            {
                item.Value.Dispose();
                item.Key.Release();
            }
            
            _spawnedEntitiesToRemoveReason.Clear();
            
            _inProcess = false;
        }
        
        private void SpawnEnemies()
        {
            foreach (EnemyItemConfig enemy in _clearAllEnemiesStageConfig.EnemyItemConfigs)
            {
                SpawnEnemy(enemy);
            }
        }

        private void SpawnEnemy(EnemyItemConfig enemy)
        {
            Entity spawnedEnemy = _enemyFactory.Create(enemy.EntityType, enemy.SpawnPosition);
            
            IDisposable removeReason = spawnedEnemy.Get<IsDead>().Subscribe((oldValue, isDead) =>
            {
                if (isDead)
                {
                    IDisposable disposable = _spawnedEntitiesToRemoveReason[spawnedEnemy];
                    disposable.Dispose();
                    _spawnedEntitiesToRemoveReason.Remove(spawnedEnemy);
                }
            });
            
            _spawnedEntitiesToRemoveReason.Add(spawnedEnemy,  removeReason);
        }
        
        private void ProcessEnd()
        {
            _inProcess = false;
            _completed?.Invoke();
        }
    }
}