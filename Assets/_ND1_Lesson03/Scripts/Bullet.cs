using UnityEngine;

/// <summary>
/// 弾丸クラス
/// ------------------------
/// ・ふるまい
/// 　- 右に向かって「等速直線運動」
/// 　- 敵に当たると「消える」
/// </summary>
public class Bullet : MonoBehaviour
{


    void Start()
    {
        
    }


    void Update()
    {
        Movement();     // 移動メソッドを実行

        if (transform.position.x > 15)
        {   // ★ オブジェクトのx座標が[15]よりも小さい値になったら...
            Dead();
        }
    }


    /// <summary>
    /// 動くメソッド
    /// </summary>
    public void Movement()
    {
        transform.Translate(3 * Time.deltaTime, 0, 0);
    }


    /// <summary>
    /// 消えるメソッド
    /// </summary>
    public void Dead()
    {
        Debug.Log($"[Bullet.cs] {transform.name} が削除されました...");
        Destroy(gameObject);
    }


    /// <summary>
    /// 重なる衝突判定
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"{collision.name} と重なりました。");

        // もし、衝突したオブジェクトのタグが、
        // "Enemy"という文字列と等しい場合は、敵とぶつかった
        if (collision.transform.tag == "Enemy")
        {
            Dead();     // 自分(Player)を隠す
        }
    }
}
