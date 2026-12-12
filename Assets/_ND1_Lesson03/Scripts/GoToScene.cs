using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// キーボードで画面を切替えるクラス
/// </summary>
public class GoToScene : MonoBehaviour
{
    // === 変数の宣言 === //
    public string SceneName;    // シーン名の変数
    public Key submitKey;       // 「決定」キーの選択


    void Start()
    {

    }


    void Update()
    {
        if( Keyboard.current[submitKey].wasPressedThisFrame)
        {   // [設定した]キーを押すと画面遷移を実行
            SceneChange();
        }
    }


    /// <summary>
    /// 画面遷移
    /// </summary>
    public void SceneChange()
    {
        // === 条件分岐を使った各シーンの遷移処理 === //
        //if (SceneManager.GetActiveScene().name == "GameOver")
        //{
        //    SceneManager.LoadScene("Title");
        //} else if ( SceneManager.GetActiveScene().name == "Title")
        //{
        //    SceneManager.LoadScene("SampleScene");
        //}

        // === 変数を使った各シーンの遷移処理 === //
        SceneManager.LoadScene(SceneName);
    }
}
