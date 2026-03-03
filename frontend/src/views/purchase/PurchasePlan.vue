<template>
  <div class="purchase-plan-container">
    <h2>采购计划管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="计划名称">
          <el-input v-model="searchForm.name" placeholder="请输入计划名称"></el-input>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="searchForm.status" placeholder="请选择状态">
            <el-option label="未审批" value="pending"></el-option>
            <el-option label="已审批" value="approved"></el-option>
            <el-option label="已执行" value="executed"></el-option>
            <el-option label="已拒绝" value="rejected"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增采购计划</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="purchasePlanList" style="width: 100%">
        <el-table-column prop="id" label="计划编号" width="120"></el-table-column>
        <el-table-column prop="name" label="计划名称"></el-table-column>
        <el-table-column prop="totalAmount" label="计划金额" width="120"></el-table-column>
        <el-table-column prop="createDate" label="创建日期" width="150"></el-table-column>
        <el-table-column prop="creator" label="创建人" width="120"></el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="scope.row.status === 'pending' ? 'info' : scope.row.status === 'approved' ? 'success' : scope.row.status === 'executed' ? 'warning' : 'danger'">
              {{ scope.row.status === 'pending' ? '未审批' : scope.row.status === 'approved' ? '已审批' : scope.row.status === 'executed' ? '已执行' : '已拒绝' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
            <el-button size="small" type="success" v-if="scope.row.status === 'approved'">执行</el-button>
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
  name: '',
  status: ''
})

const purchasePlanList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.name = ''
  searchForm.status = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const handleAdd = () => {
  // 打开新增对话框
  console.log('新增采购计划')
}

// 模拟数据
purchasePlanList.value = [
  {
    id: 'PP001',
    name: '2024年1月采购计划',
    totalAmount: 50000,
    createDate: '2024-01-05',
    creator: '张三',
    status: 'approved'
  },
  {
    id: 'PP002',
    name: '重点耗材紧急采购计划',
    totalAmount: 20000,
    createDate: '2024-01-10',
    creator: '李四',
    status: 'pending'
  },
  {
    id: 'PP003',
    name: '2023年12月采购计划',
    totalAmount: 80000,
    createDate: '2023-12-20',
    creator: '王五',
    status: 'executed'
  }
]

total.value = purchasePlanList.value.length
</script>

<style scoped>
.purchase-plan-container {
  padding: 20px;
}
</style>