<template>
  <div class="stock-out-container">
    <h2>出库管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="耗材名称">
          <el-input v-model="searchForm.name" placeholder="请输入耗材名称"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增出库</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="stockOutList" style="width: 100%">
        <el-table-column prop="id" label="出库编号" width="120"></el-table-column>
        <el-table-column prop="consumableName" label="耗材名称"></el-table-column>
        <el-table-column prop="quantity" label="出库数量" width="100"></el-table-column>
        <el-table-column prop="department" label="领用科室" width="150"></el-table-column>
        <el-table-column prop="outDate" label="出库日期" width="150"></el-table-column>
        <el-table-column prop="operator" label="操作人" width="120"></el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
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
  name: ''
})

const stockOutList = ref([])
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
  console.log('新增出库')
}

// 模拟数据
stockOutList.value = [
  {
    id: 'OUT001',
    consumableName: '一次性活检钳',
    quantity: 10,
    department: '消化内科',
    outDate: '2024-01-03',
    operator: '王五'
  },
  {
    id: 'OUT002',
    consumableName: '一次性注射针',
    quantity: 20,
    department: '内镜中心',
    outDate: '2024-01-04',
    operator: '赵六'
  }
]

total.value = stockOutList.value.length
</script>

<style scoped>
.stock-out-container {
  padding: 20px;
}
</style>