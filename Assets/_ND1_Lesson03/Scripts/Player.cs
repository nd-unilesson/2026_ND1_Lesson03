// ====== 機能の読み込み ====== //
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


/// <summary>
/// プレイヤークラス
/// ------------------------
/// ・ふるまい
/// 　- キーボードで「移動」操作
/// 　- 敵に当たると「消える」
/// 　- キーボードで「射撃」
/// </summary>
public class Player : MonoBehaviour
{
    // === 変数の宣言 === //
    public GameObject bulletPrefab;     // 弾丸のプレハブを設定する


    void Start()
    {
        
    }


    void Update()
    {
        Movement();     // メソッドを実行
        Shot();         // 射撃メソッドを実装
    }


    /// <summary>
    /// 移動するメソッド
    /// </summary>
    public void Movement()
    {
        if(Keyboard.current.upArrowKey.isPressed == true)
        {
            transform.Translate(0f, 5f * Time.deltaTime, 0f);
        }

        if(Keyboard.current.leftArrowKey.isPressed == true)
        {
            transform.Translate(-5f * Time.deltaTime, 0f, 0f);
        }

        if(Keyboard.current.rightArrowKey.isPressed == true)
        {
            transform.Translate(5f * Time.deltaTime, 0f, 0f);
        }

        if(Keyboard.current.downArrowKey.isPressed == true)
        {
            transform.Translate(0, -5f * Time.deltaTime, 0f);
        }
    }

    /// <summary>
    /// 消えるメソッド
    /// </summary>
    public void Dead()
    {
        Destroy( gameObject );
    }


    /// <summary>
    /// 射撃するメソッド
    /// </summary>
    public void Shot()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame == true)
        {
            Debug.Log("射撃します。");

            // 弾丸の生成
            Instantiate(
                bulletPrefab,               // 引数1：増やしたいオブジェクト 
                transform.position,         // 引数2：自身（Player）の座標
                Quaternion.Euler(0, 0, 0)   // 引数3：角度
            );
        }
    }


    /// <summary>
    /// 重なる衝突判定
    /// </summary>
    private void OnTriggerEnter2D( Collider2D collision )
    {
        Debug.Log($"{collision.name} と重なりました。");
        // もし、衝突したオブジェクトのタグが、
        // "Enemy"という文字列と等しい場合は、敵とぶつかった
        if( collision.transform.tag == "Enemy" )
        {
            Dead();     // 自分(Player)を隠す

            // 画面を切替える（画面遷移）
            SceneManager.LoadScene("GameOver");
        }
    }
}
