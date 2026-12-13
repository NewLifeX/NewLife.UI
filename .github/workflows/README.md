name: ci

# 本目录集中存放仓库级工作流。
#
# test.yml         日常构建与测试（Windows + Linux），含离屏渲染与 Linux 显示探测
# publish.yml      正式发版：标签触发，打包、消费端冒烟、推 NuGet 与 GitHub Release
# publish-beta.yml master 变更后的预发布包
# aot.yml          NativeAOT 发布与运行验证
# readme.yml       README 多语言与包版一致性校验
