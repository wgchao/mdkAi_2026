<template>
  <div class="login-container">
    <div class="login-form">
      <h2>消化内镜耗材管理系统</h2>
      <el-form
        :model="loginForm"
        :rules="loginRules"
        ref="loginFormRef"
        label-width="80px"
      >
        <el-form-item label="账号" prop="username">
          <el-input v-model="loginForm.username" placeholder="请输入账号"></el-input>
        </el-form-item>
        <el-form-item label="密码" prop="password">
          <el-input
            v-model="loginForm.password"
            type="password"
            placeholder="请输入密码"
            show-password
          ></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleLogin" :loading="loading" style="width: 100%">登录</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../store/user'
import { ElMessage } from 'element-plus'
import request from '../utils/request'

const router = useRouter()
const userStore = useUserStore()
const loginFormRef = ref(null)
const loading = ref(false)

const loginForm = reactive({
  username: '',
  password: ''
})

const loginRules = {
  username: [
    { required: true, message: '请输入账号', trigger: 'blur' }
  ],
  password: [
    { required: true, message: '请输入密码', trigger: 'blur' }
  ]
}

const handleLogin = async () => {
  console.log('开始登录')
  if (!loginFormRef.value) {
    console.error('loginFormRef.value为null')
    return
  }
  
  console.log('开始表单验证')
  await loginFormRef.value.validate(async (valid) => {
    console.log('表单验证结果:', valid)
    if (valid) {
      try {
        loading.value = true
        console.log('开始发送登录请求:', {
          username: loginForm.username,
          password: loginForm.password
        })
        // 调用真实的登录API
        const response = await request.post('/api/auth/login', {
          username: loginForm.username,
          password: loginForm.password
        })
        
        console.log('登录请求成功:', response)
        // 登录成功，存储token和用户信息
        const { token, user } = response
        userStore.setToken(token)
        userStore.setUserInfo(user)
        
        ElMessage.success('登录成功')
        router.push('/basic-info/consumable-category')
      } catch (error) {
        console.error('登录失败:', error)
        // 显示后端返回的具体错误消息
        const errorMessage = error.message || '登录失败，请检查账号密码'
        ElMessage.error(errorMessage)
      } finally {
        loading.value = false
      }
    }
  })
}
</script>

<style scoped>
.login-container {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 100vh;
  background-color: #f5f7fa;
}

.login-form {
  width: 400px;
  padding: 30px;
  background-color: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.login-form h2 {
  text-align: center;
  margin-bottom: 30px;
  color: #303133;
}

.el-button {
  margin-top: 20px;
}
</style>