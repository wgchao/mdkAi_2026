<template>
  <div class="app">
    <router-view />
  </div>
</template>

<script setup>
// App.vue 是根组件，主要负责路由的出口
</script>

<style>
/* 全局样式 */
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: 'Helvetica Neue', Helvetica, 'PingFang SC', 'Hiragino Sans GB', 'Microsoft YaHei', '微软雅黑', Arial, sans-serif;
  font-size: 14px;
  line-height: 1.5;
  color: #333;
  background-color: #f5f7fa;
}

.app {
  height: 100vh;
  overflow: hidden;
}
</style>