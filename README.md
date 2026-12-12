# ND1_Lesson03 『2D 横スクロールシューティングゲームサンプル』
## 2026-12-12 Update.
### 画面遷移の実装(SceneManager.LoadScene)
 - TitleとGameOverの追加
 - 各画面の遷移（[GoToScene.cs](https://github.com/nd-unilesson/2026_ND1_Lesson03/blob/main/Assets/_ND1_Lesson03/Scripts/GoToScene.cs)）
 - 3DObject/TextMeshPro での装飾

<img width="480" height="270" alt="nd1_lesson03_20261212" src="https://github.com/user-attachments/assets/02c08616-dc38-4692-8e77-a0d2580503b5" />


## 2026-12-05 Update.
### 衝突判定の実装
 - 弾丸の発射 / 移動 ([Bullet.cs](https://github.com/nd-unilesson/2026_ND1_Lesson03/blob/main/Assets/_ND1_Lesson03/Scripts/Bullet.cs))
 - 敵 vs プレイヤーの判定
 - 弾丸 vs 敵の判定


## 2026-11-28 Update.
### Playerの実装
 - Player.cs
 - [ ] キーボード操作で上下左右に移動させる
 - [ ] 衝突判定用のメソッドを定義する（OnTriggerEnter2D）

<img width="480" height="270" alt="nd1_lesson03_20261128" src="https://github.com/user-attachments/assets/7cf3f602-c4c6-4e4d-887d-3998ead4cc09" />


## 2026-11-21 Update.
### Enemyの実装
- [Enemy.cs](https://github.com/nd-unilesson/2026_ND1_Lesson03/blob/main/Assets/_ND1_Lesson03/Scripts/Enemy.cs)
- [ ] 敵を左方向に移動させる(Translate)

### Spawnerの改良
- [Spawner.cs](https://github.com/nd-unilesson/2026_ND1_Lesson03/blob/main/Assets/_ND1_Lesson03/Scripts/Spawner.cs)
- [ ] 指定した座標にオブジェクトを複製させる

<img width="480" height="270" alt="nd1_lesson03_20261121" src="https://github.com/user-attachments/assets/a8a2b1f2-9af5-4252-95df-d91649cebf43" />


## 2026-11-07 Update.
### プレハブ
### Instantiateメソッド

<img width="480" height="270" alt="Movie_001" src="https://github.com/user-attachments/assets/8dec97aa-22a0-49a3-9de3-1187f087fe08" />
