<template>
  <div class="user-container">
    <h2>用户管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="用户名">
          <el-input v-model="searchForm.username" placeholder="请输入用户名"></el-input>
        </el-form-item>
        <el-form-item label="姓名">
          <el-input v-model="searchForm.name" placeholder="请输入姓名"></el-input>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="searchForm.status" placeholder="请选择状态">
            <el-option label="启用" value="enabled"></el-option>
            <el-option label="禁用" value="disabled"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增用户</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="userList" style="width: 100%">
        <el-table-column prop="id" label="用户ID" width="100"></el-table-column>
        <el-table-column prop="username" label="用户名" width="150"></el-table-column>
        <el-table-column prop="name" label="姓名"></el-table-column>
        <el-table-column prop="role" label="角色" width="120"></el-table-column>
        <el-table-column prop="department" label="所属科室" width="150"></el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-switch
              v-model="scope.row.status"
              active-value="enabled"
              inactive-value="disabled"
              @change="handleStatusChange(scope.row)"
            ></el-switch>
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">编辑</el-button>
            <el-button size="small" type="danger">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        class="mt-4"
      ></el-pagination>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

const searchForm = reactive({
  username: '',
  name: '',
  status: ''
})

const userList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.username = ''
  searchForm.name = ''
  searchForm.status = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const handleStatusChange = (row) => {
  // 处理状态变更
  console.log('状态变更:', row)
}

const handleAdd = () => {
  // 打开新增对话框
  console.log('新增用户')
}

// 模拟数据
userList.value = [
  {
    id: 1,
    username: 'admin',
    name: '管理员',
    role: '超级管理员',
    department: '信息中心',
    status: 'enabled',
    createTime: '2024-01-01 00:00:00'
  },
  {
    id: 2,
    username: 'user1',
    name: '张三',
    role: '普通用户',
    department: '消化内科',
    status: 'enabled',
    createTime: '2024-01-02 10:00:00'
  },
  {
    id: 3,
    username: 'user2',
    name: '李四',
    role: '普通用户',
    department: '内镜中心',
    status: 'disabled',
    createTime: '2024-01-03 14:00:00'
  }
]

total.value = userList.value.length
</script>

<style scoped>
.user-container {
  padding: 20px;
}
</style>