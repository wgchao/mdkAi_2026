<template>
  <div class="home-container">
    <!-- 顶部导航栏 -->
    <header class="header">
      <div class="logo">消化内镜耗材管理系统</div>
      <div class="user-info">
        <span>{{ userStore.userInfo?.name || '管理员' }}</span>
        <el-dropdown>
          <el-button type="text">
            <el-icon><Setting /></el-icon>
          </el-button>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item @click="handleLogout">退出登录</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </header>
    
    <!-- 主内容区 -->
    <div class="main-content">
      <!-- 左侧菜单 -->
      <aside class="sidebar">
        <el-menu
          :default-active="activeMenu"
          class="el-menu-vertical"
          router
          @select="handleMenuSelect"
        >
          <!-- 基础信息管理 -->
          <el-sub-menu index="basic-info">
            <template #title>
              <el-icon><List /></el-icon>
              <span>基础信息管理</span>
            </template>
            <el-menu-item index="/basic-info/consumable-category">耗材分类维护</el-menu-item>
            <el-menu-item index="/basic-info/consumable-info">耗材信息管理</el-menu-item>
            <el-menu-item index="/basic-info/supplier">供应商管理</el-menu-item>
            <el-menu-item index="/basic-info/device">内镜设备管理</el-menu-item>
          </el-sub-menu>
          
          <!-- 库存管理 -->
          <el-sub-menu index="inventory">
            <template #title>
              <el-icon><Goods /></el-icon>
              <span>库存管理</span>
            </template>
            <el-menu-item index="/inventory/stock-in">入库管理</el-menu-item>
            <el-menu-item index="/inventory/stock-out">出库管理</el-menu-item>
            <el-menu-item index="/inventory/stock-monitor">库存监控</el-menu-item>
          </el-sub-menu>
          
          <!-- 库存盘点 -->
          <el-sub-menu index="inventory-check">
            <template #title>
              <el-icon><DataAnalysis /></el-icon>
              <span>库存盘点</span>
            </template>
            <el-menu-item index="/inventory-check/check-plan">盘点计划管理</el-menu-item>
            <el-menu-item index="/inventory-check/check-record">盘点记录管理</el-menu-item>
          </el-sub-menu>
          
          <!-- 采购管理 -->
          <el-sub-menu index="purchase">
            <template #title>
              <el-icon><ShoppingCart /></el-icon>
              <span>采购管理</span>
            </template>
            <el-menu-item index="/purchase/purchase-plan">采购计划管理</el-menu-item>
            <el-menu-item index="/purchase/purchase-execution">采购执行管理</el-menu-item>
          </el-sub-menu>
          
          <!-- 合规管理 -->
          <el-sub-menu index="compliance">
            <template #title>
              <el-icon><DocumentChecked /></el-icon>
              <span>合规管理</span>
            </template>
            <el-menu-item index="/compliance/qualification">资质合规管理</el-menu-item>
            <el-menu-item index="/compliance/expired-consumable">过期耗材管理</el-menu-item>
          </el-sub-menu>
          
          <!-- 统计分析 -->
          <el-sub-menu index="statistics">
            <template #title>
              <el-icon><PieChart /></el-icon>
              <span>统计分析</span>
            </template>
            <el-menu-item index="/statistics/inventory-statistics">库存统计分析</el-menu-item>
            <el-menu-item index="/statistics/stock-statistics">出入库统计分析</el-menu-item>
            <el-menu-item index="/statistics/purchase-statistics">采购统计分析</el-menu-item>
            <el-menu-item index="/statistics/usage-statistics">耗材使用统计分析</el-menu-item>
          </el-sub-menu>
          
          <!-- 系统管理 -->
          <el-sub-menu index="system">
            <template #title>
              <el-icon><Management /></el-icon>
              <span>系统管理</span>
            </template>
            <el-menu-item index="/system/user">用户管理</el-menu-item>
            <el-menu-item index="/system/role">角色管理</el-menu-item>
            <el-menu-item index="/system/log">系统日志管理</el-menu-item>
          </el-sub-menu>
        </el-menu>
      </aside>
      
      <!-- 右侧内容区 -->
      <main class="content">
        <router-view v-slot="{ Component }">
          <transition name="fade" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </main>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useUserStore } from '../store/user'
import { ElMessage } from 'element-plus'
import { List, Goods, DataAnalysis, ShoppingCart, PieChart, Management, DocumentChecked, Setting } from '@element-plus/icons-vue'

const router = useRouter()
const route = useRoute()
const userStore = useUserStore()

const activeMenu = ref('')

// 计算当前激活的菜单
const handleMenuSelect = (key) => {
  activeMenu.value = key
}

// 处理退出登录
const handleLogout = () => {
  userStore.logout()
  ElMessage.success('退出登录成功')
  router.push('/login')
}

// 初始化
onMounted(() => {
  // 检查登录状态
  if (!userStore.getIsLoggedIn) {
    router.push('/login')
  }
})
</script>

<style scoped>
.home-container {
  display: flex;
  flex-direction: column;
  height: 100vh;
  overflow: hidden;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  height: 60px;
  padding: 0 20px;
  background-color: #fff;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  z-index: 100;
}

.logo {
  font-size: 18px;
  font-weight: bold;
  color: #409EFF;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 10px;
}

.main-content {
  display: flex;
  flex: 1;
  overflow: hidden;
}

.sidebar {
  width: 200px;
  background-color: #f5f7fa;
  border-right: 1px solid #e4e7ed;
  overflow-y: auto;
}

.el-menu-vertical {
  height: 100%;
}

.content {
  flex: 1;
  padding: 20px;
  overflow-y: auto;
  background-color: #f5f7fa;
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}
</style>