using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.STG.Player;
using Unity.STG.Enemy;
using Unity.STG.Props;
using Unity.STG.Weapon;
using Unity.STG.UI;
using TMPro;
using System.Linq;

namespace Unity.STG.Game
{
    public enum GameState
    { 
        Start,
        GamePlay,
        BreakTime,
        GameFinish
    }

    public class GameDirector : MonoBehaviour
    {
        [Header("Information")]
        [SerializeField] bool CanSkipStart = false;
        [SerializeField] PlayerController PlayerPrefab;
        [SerializeField] float ChangeRoundTime = 0.0f;
        [SerializeField] TextMeshProUGUI CurrentTimeText = null;
        
        [SerializeField] string titleSceneName;
        public string TitleSceneName => titleSceneName;

        [SerializeField] Vector3 BreakTimeChangeScrollVelocity;

        [Header("GamePlay")]
        [SerializeField] string BGMName;
        [SerializeField] string BossBGMName;

        [SerializeField] Vector3 GamePlayScrollVelocity;
        public Vector3 CurrentStageScrollVelocity { get; private set; }
        [SerializeField] Vector3 playerStartPosition;
        public Vector3 PlayerStartPosition => playerStartPosition;


        [Header("BreakTime")]
        [SerializeField] float BreakTime;
        public Vector3 PlayerPositionInBreakTime;

        private static GameDirector _instance;
        public GameState CurrentGameState { get; private set; }

        private EnemyManager m_EnemyManager;
        private BulletManager m_BulleManager;
        private BreakTimeShopHUD m_BreakTimeHUD;
        private PlayerInputHandler m_InputHandler;
        private GameOverManager m_GameOverManager;
        private StageController m_StageController;
        private PlayerInfoBar m_PlayerInfoHUD;

        private int m_CurrentRound = 0;
        private float m_TimeToNextBreakTime;
        private float m_AllSurvivalTime;
        private bool m_IsCountTime;

        private bool m_IsWaiting = false;

        public Vector2 m_MoveRange = new Vector2(5.8f, 4.8f);

        [Header("GameFinishMessage")]
        [SerializeField] string gameOverResultText;
        public string GameOverResultText => gameOverResultText;

        [SerializeField] string gameClearResultText;
        public string GameClearResultText => gameClearResultText;

        [SerializeField] string gameClearMessage;
        public  string GameClearMessage => gameClearMessage;

        public static GameDirector Instance
        {
            get
            {
                if (_instance == null)
                {
                    // シーン内から検索（既存のインスタンスがない場合に限り）
                    _instance = FindObjectOfType<GameDirector>();
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }

            m_EnemyManager = GetComponent<EnemyManager>();
            m_BulleManager = GetComponent<BulletManager>();
            m_BreakTimeHUD = GetComponentInChildren<BreakTimeShopHUD>();
            m_GameOverManager = GetComponentInChildren<GameOverManager>();
            m_StageController = GetComponentInChildren<StageController>();
            m_PlayerInfoHUD = GetComponentInChildren<PlayerInfoBar>();

            //プレイヤースポーン
            var playerFactoy = new PlayerFactory();
            playerFactoy.CreatePlayer(PlayerPrefab,PlayerStartPosition, new Quaternion());
        }

        private void Start()
        {
            m_InputHandler = PlayerInputHandler.s_InputHandler;
            m_InputHandler.m_CanInput = false;
            CurrentStageScrollVelocity = new Vector3();
            m_IsCountTime = false;
            m_PlayerInfoHUD.FlashHUDImage.enabled = true;
            ChangeGameState(GameState.GamePlay);
        }

        public void Update()
        {
            if (m_IsCountTime)
            {
                CountBreakTime();
            }
        }

        private void CountBreakTime()
        {
            if (CurrentGameState == GameState.BreakTime||
                CurrentGameState == GameState.GameFinish||
                m_EnemyManager.IsBossRound(m_CurrentRound)
                ) return;

            if (m_TimeToNextBreakTime > 0.0f)
            {
                m_TimeToNextBreakTime -= Time.deltaTime;
            }
            else
            {
                m_AllSurvivalTime += BreakTime;
                m_TimeToNextBreakTime = 0.0f;
                ChangeGameState(GameState.BreakTime);
            }

            if(CurrentTimeText!=null)
            {
                CurrentTimeText.text = (Mathf.Floor(m_TimeToNextBreakTime * 100) / 100) + " M";
            }
        }

        public void ChangeGameState(GameState newState)
        {
            switch (newState)
            {
                case GameState.GamePlay:
                    if (CanSkipStart)
                    {
                        m_PlayerInfoHUD.FlashHUDImage.enabled = false;
                        StartGamePlay();
                    }
                    else
                    {
                        StartCoroutine(ChangeGamePlay());
                    }
                    CurrentGameState = GameState.GamePlay;
                    break;
                case GameState.BreakTime:
                    StartCoroutine(StartBreakTime());
                    break;
                case GameState.GameFinish:
                    GameFinish();
                    CurrentGameState = newState;
                    break;
                default:
                    break;
            }
        }

        private void StartEnemySpawnTime()
        {
            m_EnemyManager?.StartSpawnEnemies(m_CurrentRound);
        }

        private void GameFinish()
        {
            AudioManager.Instance.StopBGM();
            m_InputHandler.m_CanInput = false;
            m_EnemyManager.FinishSpawnEnemies();
            m_BulleManager.ReleaseActiveBullets();
            CurrentStageScrollVelocity = new Vector3();
        }

        public void GameOver()
        {
            ChangeGameState(GameState.GameFinish);
            m_AllSurvivalTime += BreakTime - m_TimeToNextBreakTime;
            string timeText = Mathf.Floor(m_AllSurvivalTime * 100) / 100  + " M";
            string result = string.Format(GameOverResultText, timeText);
            m_GameOverManager.UpdateGameMessage(result);
            m_GameOverManager.enabled = true;
        }

        public void GameClear()
        {
            ChangeGameState(GameState.GameFinish);

            StartCoroutine(Ending());
        }

        private IEnumerator Ending()
        {
            while (!PlayerController.m_Player.PlayerMovement(PlayerStartPosition, 0.1f, 0.4f))
            {
                yield return null;
            }

            PlayerController.m_Player.PlayerIdleMovement(true);
            m_AllSurvivalTime += BreakTime - m_TimeToNextBreakTime;
            string timeText = Mathf.Floor(m_AllSurvivalTime * 100) / 100 + " M";
            string result = string.Format(GameClearResultText, timeText);
            m_GameOverManager.UpdateGameMessage(result + "\n" + GameClearMessage);
            m_GameOverManager.enabled = true;
        }

        private IEnumerator StartBreakTime()
        {
            CurrentStageScrollVelocity = BreakTimeChangeScrollVelocity;
            m_IsCountTime = false;
            m_InputHandler.m_CanInput = false;
            //画面外の毒沼、ステージ上の敵、発射物削除
            m_StageController.SetActiveGenerateSwamp(false);
            m_StageController.OnDisablePoisonSwamp();
            m_EnemyManager.FinishSpawnEnemies();
            m_BulleManager.ReleaseActiveBullets();

            m_CurrentRound++;

            m_PlayerInfoHUD.SetTextInNextRoundText(GetNextRoundText());

            yield return new WaitForSeconds(1.0f);

            m_StageController.SpawnShop();

            //一旦お店が出てくるあたりまでプレイヤーを進ませる
            StartCoroutine(MoveToPlayer(PlayerPositionInBreakTime));

            yield return new WaitForSeconds(ChangeRoundTime);
            
            CurrentStageScrollVelocity = new Vector3(
                    CurrentStageScrollVelocity.x,
                    0.0f,
                    CurrentStageScrollVelocity.z
                    );

            //お店入口に移動
            while (!PlayerController.m_Player.PlayerMovement(m_StageController.GetShopPosition(), 0.1f, 0.4f)) 
            {
                yield return null;
            }

            //棒立ちアニメーション
            PlayerController.m_Player.PlayerIdleMovement(true);

            CurrentGameState = GameState.BreakTime;
            m_BreakTimeHUD.StartBreakTime();
        }

        private IEnumerator ChangeGamePlay()
        {
            m_PlayerInfoHUD.SetActiveNextRoundText(false);

            //ボス階はBGMを止める
            if (m_EnemyManager.IsBossRound(m_CurrentRound))
            {
                AudioManager.Instance.StopBGM();
            }

            StartCoroutine(m_PlayerInfoHUD.ViewGameMessage(1.0f,GetNextRoundText()));

            yield return new WaitForSeconds(1.0f);

            // フェードアウト
            yield return StartCoroutine(m_PlayerInfoHUD.FadeOut(0.5f));

            StartGamePlay();
        }

        private void StartGamePlay()
        {
            CurrentStageScrollVelocity = GamePlayScrollVelocity;

            //ボスラウンド
            if (m_EnemyManager.IsBossRound(m_CurrentRound))
            {
                StartCoroutine(SpawnBossEvent());
                return;
            }

            //ボスラウンドではない
            //毒沼発生
            m_StageController.SetActiveGenerateSwamp(true);

            //最終フロア一回手前から生成頻度は最大値にする
            float ratio = 
                (m_CurrentRound + 2.0f) < m_EnemyManager.GetWaveCount()?
                (m_CurrentRound + 2.0f) / (float)m_EnemyManager.GetWaveCount():
                1.0f;
            m_StageController.SetGenerateRatio(ratio);

            AudioManager.Instance.PlayBGM(BGMName);
            StartEnemySpawnTime();
            m_TimeToNextBreakTime = BreakTime;
            m_InputHandler.m_CanInput = true;
            m_IsCountTime = true;
        }

        private IEnumerator SpawnBossEvent()
        {
            CurrentTimeText.text = "??? M";
            m_StageController.SetActiveGenerateSwamp(false);

            //画面点滅
            yield return m_PlayerInfoHUD.FlashScreen(1,1.0f,new Color(0.6f,0,0),"BossSpawnAlert");

            yield return new WaitForSeconds(0.2f);

            //ボススポーン
            StartEnemySpawnTime();
            m_TimeToNextBreakTime = BreakTime;
            m_InputHandler.m_CanInput = true;
            m_IsCountTime = true;

            yield return new WaitForSeconds(0.5f);

            AudioManager.Instance.PlayBGM(BossBGMName);
        }

        public IEnumerator ChangeFloor()
        {
            PlayerController.m_Player.PlayerIdleMovement(false);

            Vector3 movePosition = PlayerController.m_Player.transform.position + new Vector3(1.0f,0.0f,0.0f);
            Vector3 stairPosition = m_StageController.GetStairPosition();

            //一旦右に移動
            while (!PlayerController.m_Player.PlayerMovement(movePosition,0.1f,0.5f))
            {
                yield return null;
            }

            //階段に移動
            while (!PlayerController.m_Player.PlayerMovement(stairPosition, 0.3f, 0.5f))
            {
                yield return null;
            }
            
            //フェードイン
            yield return StartCoroutine(m_PlayerInfoHUD.FadeIn(0.5f, Color.black));

            PlayerController.m_Player.transform.position = PlayerStartPosition;

            m_StageController.DestoryShop();
            m_StageController.OnDestroyPoisonSwamp();

            ChangeGameState(GameState.GamePlay);
        }

        private IEnumerator MoveToPlayer(Vector3 movePosi)
        {
            while (!PlayerController.m_Player.PlayerMovement(movePosi, 0.1f, 0.5f))
            {
                yield return null;
            }

            yield break;
        }

        private string GetNextRoundText()
        {
            //次のフロアがある
            if (HasNextFloor())
            {
                return (m_CurrentRound + 1) + "F";
            }

            return "最終フロア";
        }

        private bool HasNextFloor()
        {
            return m_CurrentRound + 1 < m_EnemyManager.GetWaveCount();
        }
    }
}
