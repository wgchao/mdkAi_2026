<template>
  <div class="role-container">
    <h2>角色管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="角色名称">
          <el-input v-model="searchForm.name" placeholder="请输入角色名称"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增角色</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="roleList" style="width: 100%">
        <el-table-column prop="id" label="角色ID" width="100"></el-table-column>
        <el-table-column prop="name" label="角色名称"></el-table-column>
        <el-table-column prop="description" label="角色描述"></el-table-column>
        <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
        <el-table-column label="操作" width="180" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">编辑</el-button>
            <el-button size="small" type="success">权限设置</el-button>
            <el-button size="small" type="danger" v-if="scope.row.id !== 1">删除</el-button>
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
  name: ''
})

const roleList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.name = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const handleAdd = () => {
  // 打开新增对话框
  console.log('新增角色')
}

// 模拟数据
roleList.value = [
  {
    id: 1,
    name: '超级管理员',
    description: '系统最高权限，可访问所有功能',
    createTime: '2024-01-01 00:00:00'
  },
  {
    id: 2,
    name: '系统管理员',
    description: '系统管理权限，可管理用户和角色',
    createTime: '2024-01-02 10:00:00'
  },
  {
    id: 3,
    name: '仓库管理员',
    description: '仓库管理权限，可管理库存和出入库',
    createTime: '2024-01-03 14:00:00'
  },
  {
    id: 4,
    name: '采购专员',
    description: '采购管理权限，可管理采购计划和执行',
    createTime: '2024-01-04 09:00:00'
  },
  {
    id: 5,
    name: '普通用户',
    description: '基础权限，可查看和使用部分功能',
    createTime: '2024-01-05 11:00:00'
  }
]

total.value = roleList.value.length
</script>

<style scoped>
.role-container {
  padding: 20px;
}
</style>