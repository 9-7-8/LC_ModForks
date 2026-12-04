# Changelog

## 81.0.0 (MirrorDecor v81 Patch)
- First release. A small plugin on top of quackandcheese's MirrorDecor 1.3.3, which it needs installed; it ships none of MirrorDecor's files.
- Only mirrors placed in the ship hold the mirror's render texture. MirrorDecor's mirror prefab has a camera that targets that texture all the time, even with no mirror bought, and Unity logged "Releasing render texture that is set as Camera.targetTexture!" after going back to the main menu (seen with MoreCompany and cosmetics). The prefab's camera no longer targets it; a small component gives it to each placed mirror while it is enabled and takes it back before the mirror is disabled or destroyed.
- MirrorDecor's `Resize` no longer releases the texture when its size hasn't changed; when it has (the LethalSettings slider), the texture is taken off its cameras, resized, and given back.
- No settings of its own; MirrorDecor's settings are unchanged.
